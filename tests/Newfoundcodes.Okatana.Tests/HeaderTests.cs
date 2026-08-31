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

namespace Newfoundcodes.Okatana.Tests;

public sealed class HeaderTests
{
    [Fact]
    public async Task SendsBearerAcceptAndUserAgent()
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{\"data\":{\"id\":\"org\"}}"));
        using var http = new HttpClient(handler);
        using var client = new OkatanaClient(http, new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_public.secret" });

        await client.Organizations.GetAsync("org");

        var request = Assert.Single(handler.Requests);
        Assert.Equal("Bearer oka_public.secret", request.Headers["Authorization"]);
        Assert.Contains("application/json", request.Headers["Accept"]);
        Assert.Contains("Newfoundcodes.Okatana", request.Headers["User-Agent"]);
    }

    [Fact]
    public async Task AuthorizationCannotBeOverridden()
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{\"data\":{\"id\":\"org\"}}"));
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_public.secret" });

        await Assert.ThrowsAsync<Newfoundcodes.Okatana.Exceptions.OkatanaRequestValidationException>(() => client.Organizations.GetAsync("org", new OkatanaRequestOptions { Headers = new Dictionary<string, string> { ["Authorization"] = "Bearer attacker" } }));
    }
}
