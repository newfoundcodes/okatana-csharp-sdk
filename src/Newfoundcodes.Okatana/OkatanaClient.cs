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

using Newfoundcodes.Okatana.Api;
using Newfoundcodes.Okatana.Internal;

namespace Newfoundcodes.Okatana;

/// <summary>Main entry point for the Okatana external API.</summary>
public sealed class OkatanaClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly OkatanaHttpTransport _transport;

    public OrganizationsApi Organizations { get; }
    public ProjectsApi Projects { get; }
    public BoardsApi Boards { get; }
    public TicketsApi Tickets { get; }
    public DocumentsApi Documents { get; }
    public Uri BaseApiUri => _transport.BaseApiUri;

    /// <summary>Creates a standalone SDK client with a managed <see cref="SocketsHttpHandler"/>.</summary>
    public OkatanaClient(OkatanaClientOptions options)
        : this(CreateStandaloneHttpClient(), options, ownsHttpClient: true) { }

    /// <summary>Creates an SDK client over a caller-managed <see cref="HttpClient"/>.</summary>
    public OkatanaClient(HttpClient httpClient, OkatanaClientOptions options)
        : this(httpClient, options, ownsHttpClient: false) { }

    private OkatanaClient(HttpClient httpClient, OkatanaClientOptions options, bool ownsHttpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _ownsHttpClient = ownsHttpClient;
        _transport = new OkatanaHttpTransport(_httpClient, options);
        Organizations = new OrganizationsApi(_transport);
        Projects = new ProjectsApi(_transport);
        Boards = new BoardsApi(_transport);
        Tickets = new TicketsApi(_transport);
        Documents = new DocumentsApi(_transport);
    }

    /// <summary>Sends a low-level JSON request through the same authentication, timeout, retry, and error pipeline.</summary>
    public Task<T> RequestAsync<T>(OkatanaRawRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var path = UrlUtilities.WithQuery(request.Path, request.Query);
        return _transport.RequestJsonAsync<T>(request.Method, path, request.Body, options, cancellationToken);
    }

    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _httpClient.Dispose();
        }
    }

    private static HttpClient CreateStandaloneHttpClient()
    {
        var client = new HttpClient(new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            AllowAutoRedirect = false
        })
        {
            Timeout = Timeout.InfiniteTimeSpan
        };

        return client;
    }
}
