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
using Newfoundcodes.Okatana.Requests;

namespace Newfoundcodes.Okatana.Tests;

public sealed class RetryTests
{
    [Fact]
    public async Task GetRetriesTransientStatus()
    {
        var handler = new TestHttpMessageHandler((_, attempt) => attempt == 1
            ? TestHttpMessageHandler.Json("{\"message\":\"temporary\"}", HttpStatusCode.ServiceUnavailable)
            : TestHttpMessageHandler.Json("{\"data\":{\"id\":\"org\"}}"));
        using var client = Create(handler, safeReadRetries: 1);

        await client.Organizations.GetAsync("org");
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task PostDoesNotRetryByDefault()
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{\"message\":\"temporary\"}", HttpStatusCode.ServiceUnavailable));
        using var client = Create(handler, safeReadRetries: 3);

        await Assert.ThrowsAsync<Newfoundcodes.Okatana.Exceptions.OkatanaApiException>(() => client.Organizations.CreateProjectAsync("org", new CreateProjectRequest { Name = "P", Key = "P" }));
        Assert.Single(handler.Requests);
    }

    private static OkatanaClient Create(TestHttpMessageHandler handler, int safeReadRetries) => new(new HttpClient(handler), new OkatanaClientOptions
    {
        BaseUrl = "https://api.example.test",
        ApiKey = "oka_x.y",
        SafeReadRetries = safeReadRetries,
        InitialRetryDelay = TimeSpan.Zero,
        MaximumRetryDelay = TimeSpan.Zero
    });
}
