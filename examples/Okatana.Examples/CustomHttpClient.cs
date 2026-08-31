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

using System.Net.Http.Headers;
using Newfoundcodes.Okatana;

namespace Okatana.Examples;

internal static class CustomHttpClient
{
    internal static async Task RunAsync()
    {
        using var sockets = new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(3) };
        using var correlation = new CorrelationHandler { InnerHandler = sockets };
        using var http = new HttpClient(correlation) { Timeout = Timeout.InfiniteTimeSpan };
        http.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));

        using var client = new OkatanaClient(http, new OkatanaClientOptions
        {
            BaseUrl = ExampleEnvironment.Required("OKATANA_URL"),
            ApiKey = ExampleEnvironment.Required("OKATANA_API_KEY"),
            Timeout = TimeSpan.FromSeconds(30)
        });

        var organization = await client.Organizations.GetAsync(ExampleEnvironment.OrganizationId, new OkatanaRequestOptions
        {
            Headers = new Dictionary<string, string> { ["X-Workload"] = "nightly-sync" }
        });
        Console.WriteLine(organization.Name ?? organization.Id);
    }

    private sealed class CorrelationHandler : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.TryAddWithoutValidation("X-Correlation-ID", Guid.NewGuid().ToString("N"));
            return base.SendAsync(request, cancellationToken);
        }
    }
}
