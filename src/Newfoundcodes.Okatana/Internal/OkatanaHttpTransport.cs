/*
 * Okatana C# SDK - A Newfoundcodes project.
 *
 * Copyright (C) 2026 Jonathan Eldy Baldivicio
 *
 * Author: Jonathan Eldy Baldivicio
 * Contact: jonathaneldy.baldivicio@newfoundcodes.com
 *
 * SPDX-License-Identifier: AGPL-3.0-or-later
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Affero General Public License as published
 * by the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * GNU Affero General Public License for more details.
 *
 * You should have received a copy of the GNU Affero General Public License
 * along with this program. If not, see <https://www.gnu.org/licenses/>.
 */

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Newfoundcodes.Okatana.Exceptions;
using Newfoundcodes.Okatana.Models;

namespace Newfoundcodes.Okatana.Internal;

internal sealed class OkatanaHttpTransport
{
    private readonly HttpClient _httpClient;
    private readonly OkatanaClientOptions _options;
    internal Uri BaseApiUri { get; }

    internal OkatanaHttpTransport(HttpClient httpClient, OkatanaClientOptions options)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        BaseApiUri = UrlUtilities.NormalizeBaseApiUri(options.BaseUrl);

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new OkatanaConfigurationException("ApiKey is required.");
        }

        if (options.Timeout <= TimeSpan.Zero)
        {
            throw new OkatanaConfigurationException("Timeout must be greater than zero.");
        }

        if (options.SafeReadRetries < 0)
        {
            throw new OkatanaConfigurationException("SafeReadRetries cannot be negative.");
        }

        if (options.InitialRetryDelay < TimeSpan.Zero || options.MaximumRetryDelay < TimeSpan.Zero)
        {
            throw new OkatanaConfigurationException("Retry delays cannot be negative.");
        }
    }

    internal async Task<T> GetDataAsync<T>(string path, IReadOnlyDictionary<string, string?>? query, OkatanaRequestOptions? options, CancellationToken cancellationToken)
    {
        var envelope = await RequestJsonAsync<ApiEnvelope<T>>(HttpMethod.Get, UrlUtilities.WithQuery(path, query), null, options, cancellationToken).ConfigureAwait(false);
        if (envelope.Data is null)
        {
            throw new OkatanaUnexpectedResponseException("The Okatana response did not contain a data value.");
        }

        return envelope.Data;
    }

    internal async Task<T> SendDataAsync<T>(HttpMethod method, string path, object? payload, OkatanaRequestOptions? options, CancellationToken cancellationToken)
    {
        var envelope = await RequestJsonAsync<ApiEnvelope<T>>(method, path, payload, options, cancellationToken).ConfigureAwait(false);
        if (envelope.Data is null)
        {
            throw new OkatanaUnexpectedResponseException("The Okatana response did not contain a data value.");
        }

        return envelope.Data;
    }

    internal async Task<IReadOnlyList<T>> GetArrayAsync<T>(string path, OkatanaRequestOptions? options, CancellationToken cancellationToken)
        => await GetDataAsync<IReadOnlyList<T>>(path, null, options, cancellationToken).ConfigureAwait(false);

    internal async Task<OkatanaPage<T>> GetPageAsync<T>(string path, IReadOnlyDictionary<string, string?>? query, OkatanaRequestOptions? options, CancellationToken cancellationToken)
        => await GetDataAsync<OkatanaPage<T>>(path, query, options, cancellationToken).ConfigureAwait(false);

    internal async Task<OkatanaPage<T>> GetNextPageAsync<T>(string nextPageUrl, OkatanaRequestOptions? options, CancellationToken cancellationToken)
    {
        var envelope = await RequestJsonAsync<ApiEnvelope<OkatanaPage<T>>>(HttpMethod.Get, nextPageUrl, null, options, cancellationToken).ConfigureAwait(false);
        if (envelope.Data is null)
        {
            throw new OkatanaUnexpectedResponseException("The Okatana response did not contain pagination data.");
        }

        return envelope.Data;
    }

    internal async Task SendNoContentAsync(HttpMethod method, string path, object? payload, OkatanaRequestOptions? options, CancellationToken cancellationToken)
        => _ = await SendCoreAsync(method, path, payload, options, cancellationToken, expectJson: false).ConfigureAwait(false);

    internal async Task<T> RequestJsonAsync<T>(HttpMethod method, string pathOrUrl, object? payload, OkatanaRequestOptions? options, CancellationToken cancellationToken)
    {
        var body = await SendCoreAsync(method, pathOrUrl, payload, options, cancellationToken, expectJson: true).ConfigureAwait(false);
        try
        {
            var result = JsonSerializer.Deserialize<T>(body!, JsonDefaults.Options) ?? throw new OkatanaUnexpectedResponseException("Okatana returned an empty JSON document.");
            return result;
        }
        catch (JsonException ex)
        {
            throw new OkatanaUnexpectedResponseException("Okatana returned JSON that could not be deserialized into the expected response type.", ex);
        }
    }

    private async Task<string?> SendCoreAsync(HttpMethod method, string pathOrUrl, object? payload, OkatanaRequestOptions? requestOptions, CancellationToken cancellationToken, bool expectJson)
    {
        var configuredRetries = requestOptions?.MaxRetries ?? (method == HttpMethod.Get ? _options.SafeReadRetries : 0);
        if (configuredRetries < 0)
        {
            throw new OkatanaRequestValidationException("MaxRetries cannot be negative.");
        }

        if (requestOptions?.Timeout is { } requestTimeout && requestTimeout <= TimeSpan.Zero)
        {
            throw new OkatanaRequestValidationException("A per-call Timeout must be greater than zero.");
        }

        var maxAttempts = configuredRetries + 1;
        Exception? lastTransportError = null;

        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(requestOptions?.Timeout ?? _options.Timeout);

            using var request = BuildRequest(method, pathOrUrl, payload, requestOptions);
            HttpResponseMessage? response = null;

            try
            {
                response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == HttpStatusCode.NoContent)
                    {
                        return null;
                    }

                    var successBody = await response.Content.ReadAsStringAsync(timeoutCts.Token).ConfigureAwait(false);
                    if (expectJson && string.IsNullOrWhiteSpace(successBody))
                    {
                        throw new OkatanaUnexpectedResponseException("Okatana returned an empty response body where JSON was expected.");
                    }

                    return successBody;
                }

                var canRetry = attempt + 1 < maxAttempts && IsTransientStatus(response.StatusCode);
                if (canRetry)
                {
                    var delay = GetRetryDelay(response, attempt);
                    response.Dispose();

                    await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
                    continue;
                }

                await ThrowApiExceptionAsync(response, timeoutCts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                lastTransportError = ex;
                if (attempt + 1 >= maxAttempts)
                {
                    throw new OkatanaTransportException("The Okatana request timed out.", ex);
                }

                await Task.Delay(GetBackoff(attempt), cancellationToken).ConfigureAwait(false);
            }
            catch (HttpRequestException ex)
            {
                lastTransportError = ex;
                if (attempt + 1 >= maxAttempts)
                {
                    throw new OkatanaTransportException("The Okatana request failed at the transport layer.", ex);
                }

                await Task.Delay(GetBackoff(attempt), cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                response?.Dispose();
            }
        }

        throw new OkatanaTransportException("The Okatana request failed after all retry attempts.", lastTransportError);
    }

    private HttpRequestMessage BuildRequest(HttpMethod method, string pathOrUrl, object? payload, OkatanaRequestOptions? requestOptions)
    {
        var uri = UrlUtilities.Resolve(BaseApiUri, pathOrUrl);
        var request = new HttpRequestMessage(method, uri);

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.TryAddWithoutValidation("User-Agent", _options.UserAgent);

        if (requestOptions?.Headers is not null)
        {
            foreach (var pair in requestOptions.Headers)
            {
                if (pair.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                {
                    throw new OkatanaRequestValidationException("Authorization is managed by the SDK and cannot be overridden per request.");
                }

                request.Headers.TryAddWithoutValidation(pair.Key, pair.Value);
            }
        }

        if (payload is not null)
        {
            var json = JsonSerializer.Serialize(payload, JsonDefaults.Options);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        return request;
    }

    private bool IsTransientStatus(HttpStatusCode status)
        => status == HttpStatusCode.TooManyRequests || status is HttpStatusCode.InternalServerError or HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout;

    private TimeSpan GetRetryDelay(HttpResponseMessage response, int attempt)
    {
        if (response.Headers.RetryAfter?.Delta is { } delta && delta >= TimeSpan.Zero)
        {
            return delta;
        }

        if (response.Headers.RetryAfter?.Date is { } date)
        {
            var until = date - DateTimeOffset.UtcNow;
            if (until > TimeSpan.Zero)
            {
                return until;
            }
        }

        return GetBackoff(attempt);
    }

    private TimeSpan GetBackoff(int attempt)
    {
        var exponential = _options.InitialRetryDelay.TotalMilliseconds * Math.Pow(2, attempt);
        var jitter = Random.Shared.NextDouble() * Math.Max(1, _options.InitialRetryDelay.TotalMilliseconds * 0.25);

        return Clamp(TimeSpan.FromMilliseconds(exponential + jitter));
    }

    private TimeSpan Clamp(TimeSpan value) => value > _options.MaximumRetryDelay ? _options.MaximumRetryDelay : value;

    private static async Task ThrowApiExceptionAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        JsonElement? json = null;

        var message = $"Okatana returned HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).";
        Dictionary<string, IReadOnlyList<string>> errors = [];

        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                using var document = JsonDocument.Parse(body);
                json = document.RootElement.Clone();

                if (document.RootElement.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                {
                    message = m.GetString() ?? message;
                }

                if (document.RootElement.TryGetProperty("errors", out var e) && e.ValueKind == JsonValueKind.Object)
                {
                    foreach (var property in e.EnumerateObject())
                    {
                        if (property.Value.ValueKind == JsonValueKind.Array)
                        {
                            errors[property.Name] = property.Value.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!).ToArray();
                        }
                    }
                }
            }
            catch (JsonException) { }
        }

        throw response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => new OkatanaAuthenticationException(message, body, json),
            HttpStatusCode.Forbidden => new OkatanaAuthorizationException(message, body, json),
            HttpStatusCode.NotFound => new OkatanaNotFoundException(message, body, json),
            HttpStatusCode.UnprocessableEntity => new OkatanaValidationException(message, body, json, errors),
            HttpStatusCode.TooManyRequests => new OkatanaRateLimitException(message, body, json, GetRetryAfter(response)),
            _ => new OkatanaApiException(response.StatusCode, message, body, json)
        };
    }

    private static TimeSpan? GetRetryAfter(HttpResponseMessage response)
    {
        if (response.Headers.RetryAfter?.Delta is { } delta)
        {
            return delta;
        }

        if (response.Headers.RetryAfter?.Date is { } date)
        {
            var value = date - DateTimeOffset.UtcNow;
            return value > TimeSpan.Zero ? value : TimeSpan.Zero;
        }

        return null;
    }
}
