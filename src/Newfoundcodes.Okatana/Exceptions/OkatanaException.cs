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
using System.Text.Json;

namespace Newfoundcodes.Okatana.Exceptions;

/// <summary>Base exception for Okatana SDK failures.</summary>
public class OkatanaException(string message, Exception? innerException = null) : Exception(message, innerException)
{
}

public sealed class OkatanaConfigurationException(string message) : OkatanaException(message)
{
}

public sealed class OkatanaRequestValidationException(string message) : OkatanaException(message)
{
}

public sealed class OkatanaTransportException(string message, Exception? innerException = null) : OkatanaException(message, innerException)
{
}

/// <summary>Represents a non-success HTTP response from Okatana.</summary>
public class OkatanaApiException(HttpStatusCode statusCode, string message, string? responseBody = null, JsonElement? responseJson = null) : OkatanaException(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
    public string? ResponseBody { get; } = responseBody;
    public JsonElement? ResponseJson { get; } = responseJson;
}

public sealed class OkatanaAuthenticationException(string message, string? body, JsonElement? json) : OkatanaApiException(HttpStatusCode.Unauthorized, message, body, json)
{
}

public sealed class OkatanaAuthorizationException(string message, string? body, JsonElement? json) : OkatanaApiException(HttpStatusCode.Forbidden, message, body, json)
{
}

public sealed class OkatanaNotFoundException(string message, string? body, JsonElement? json) : OkatanaApiException(HttpStatusCode.NotFound, message, body, json)
{
}

public sealed class OkatanaValidationException(string message, string? body, JsonElement? json, IReadOnlyDictionary<string, IReadOnlyList<string>> errors) : OkatanaApiException(HttpStatusCode.UnprocessableEntity, message, body, json)
{
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Errors { get; } = errors;
}

public sealed class OkatanaRateLimitException(string message, string? body, JsonElement? json, TimeSpan? retryAfter) : OkatanaApiException(HttpStatusCode.TooManyRequests, message, body, json)
{
    public TimeSpan? RetryAfter { get; } = retryAfter;
}

public sealed class OkatanaUnexpectedResponseException(string message, Exception? innerException = null) : OkatanaException(message, innerException)
{
}
