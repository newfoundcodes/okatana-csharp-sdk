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
using Newfoundcodes.Okatana.Exceptions;

namespace Newfoundcodes.Okatana.Tests;

public sealed class ErrorTests
{
    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, typeof(OkatanaAuthenticationException))]
    [InlineData(HttpStatusCode.Forbidden, typeof(OkatanaAuthorizationException))]
    [InlineData(HttpStatusCode.NotFound, typeof(OkatanaNotFoundException))]
    [InlineData(HttpStatusCode.UnprocessableEntity, typeof(OkatanaValidationException))]
    [InlineData(HttpStatusCode.TooManyRequests, typeof(OkatanaRateLimitException))]
    public async Task MapsKnownStatusCodes(HttpStatusCode status, Type exceptionType)
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{\"message\":\"failed\",\"errors\":{\"title\":[\"bad\"]}}", status));
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_x.y", SafeReadRetries = 0 });

        var ex = await Assert.ThrowsAnyAsync<OkatanaApiException>(() => client.Organizations.GetAsync("org"));
        Assert.Equal(exceptionType, ex.GetType());
    }

    [Fact]
    public async Task PreservesLaravelValidationErrors()
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{\"message\":\"invalid\",\"errors\":{\"title\":[\"required\",\"too long\"]}}", HttpStatusCode.UnprocessableEntity));
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_x.y" });

        var ex = await Assert.ThrowsAsync<OkatanaValidationException>(() => client.Tickets.GetAsync("t"));
        Assert.Equal(2, ex.Errors["title"].Count);
    }
}
