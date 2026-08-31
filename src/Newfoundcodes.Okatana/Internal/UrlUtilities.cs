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

using Newfoundcodes.Okatana.Exceptions;

namespace Newfoundcodes.Okatana.Internal;

internal static class UrlUtilities
{
    internal static Uri NormalizeBaseApiUri(string baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new OkatanaConfigurationException("BaseUrl is required. Okatana has no default API host.");
        }

        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
        {
            throw new OkatanaConfigurationException("BaseUrl must be an absolute HTTP or HTTPS URL.");
        }

        if (uri.Scheme is not ("http" or "https"))
        {
            throw new OkatanaConfigurationException("BaseUrl must use HTTP or HTTPS.");
        }

        if (!string.IsNullOrEmpty(uri.UserInfo))
        {
            throw new OkatanaConfigurationException("BaseUrl must not contain embedded user credentials.");
        }

        if (!string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
        {
            throw new OkatanaConfigurationException("BaseUrl must not contain a query string or fragment.");
        }

        var path = uri.AbsolutePath.TrimEnd('/');
        if (!path.EndsWith("/api/v1", StringComparison.OrdinalIgnoreCase))
        {
            path += "/api/v1";
        }

        path += "/";

        var builder = new UriBuilder(uri) { Path = path, Query = string.Empty, Fragment = string.Empty };
        return builder.Uri;
    }

    internal static string Escape(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return Uri.EscapeDataString(value);
    }

    internal static Uri Resolve(Uri baseApiUri, string pathOrUrl)
    {
        if (Uri.TryCreate(pathOrUrl, UriKind.Absolute, out var absolute))
        {
            ValidateApiUri(baseApiUri, absolute);
            return absolute;
        }

        return new Uri(baseApiUri, pathOrUrl.TrimStart('/'));
    }

    internal static void ValidateApiUri(Uri baseApiUri, Uri candidate)
    {
        var sameOrigin = candidate.Scheme.Equals(baseApiUri.Scheme, StringComparison.OrdinalIgnoreCase)
            && candidate.Host.Equals(baseApiUri.Host, StringComparison.OrdinalIgnoreCase)
            && candidate.Port == baseApiUri.Port;
        var basePath = baseApiUri.AbsolutePath.TrimEnd('/');
        var inApiPath = candidate.AbsolutePath.Equals(basePath, StringComparison.Ordinal)
            || candidate.AbsolutePath.StartsWith(basePath + "/", StringComparison.Ordinal);

        if (!sameOrigin || !inApiPath)
        {
            throw new OkatanaUnexpectedResponseException("The requested absolute URL is outside the configured Okatana API base URL.");
        }
    }

    internal static string WithQuery(string path, IReadOnlyDictionary<string, string?>? query)
    {
        if (query is null)
        {
            return path;
        }

        var parts = query.Where(x => x.Value is not null)
            .Select(x => $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value!)}")
            .ToArray();

        if (parts.Length == 0)
        {
            return path;
        }

        return path + (path.Contains('?') ? "&" : "?") + string.Join("&", parts);
    }
}
