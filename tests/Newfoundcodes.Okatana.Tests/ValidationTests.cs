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
using Newfoundcodes.Okatana.Requests;

namespace Newfoundcodes.Okatana.Tests;

public sealed class ValidationTests
{
    [Fact]
    public async Task RejectsTicketPageSizeAboveOpenApiMaximum()
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{}"));
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_x.y" });

        await Assert.ThrowsAsync<OkatanaRequestValidationException>(() => client.Projects.ListTicketsAsync("p", new ListTicketsOptions { PerPage = 201 }));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task RejectsMoreThanOneHundredNotificationRecipients()
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{}"));
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_x.y" });

        var users = Enumerable.Range(0, 101).Select(i => i.ToString()).ToArray();
        await Assert.ThrowsAsync<OkatanaRequestValidationException>(() => client.Organizations.SendNotificationsAsync("o", new SendNotificationRequest { UserIds = users, Title = "T", Body = "B" }));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task RejectsNonPositivePerCallTimeout()
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{}"));
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_x.y" });

        await Assert.ThrowsAsync<OkatanaRequestValidationException>(() => client.Organizations.GetAsync("o", new OkatanaRequestOptions { Timeout = TimeSpan.Zero }));
        Assert.Empty(handler.Requests);
    }
}
