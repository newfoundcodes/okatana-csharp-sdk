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

public sealed class PaginationTests
{
    [Fact]
    public async Task EnumeratorFollowsServerNextPageUrl()
    {
        var handler = new TestHttpMessageHandler((request, attempt) => attempt == 1
            ? TestHttpMessageHandler.Json(PageJson("https://api.example.test/api/v1/projects/p/tickets?page=2", 1))
            : TestHttpMessageHandler.Json(PageJson(null, 2)));
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_x.y" });

        var numbers = new List<int>();
        await foreach (var ticket in client.Projects.EnumerateTicketsAsync("p", new ListTicketsOptions { PerPage = 50 }))
        {
            numbers.Add(ticket.Number);
        }

        Assert.Equal(new[] { 1, 2 }, numbers);
        Assert.Contains("page=2", handler.Requests[1].Uri.Query);
    }

    [Fact]
    public async Task EnumeratorRejectsCrossOriginPaginationUrl()
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json(PageJson("https://evil.example/api/v1/projects/p/tickets?page=2", 1)));
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_x.y" });

        await Assert.ThrowsAsync<OkatanaUnexpectedResponseException>(async () =>
        {
            await foreach (var _ in client.Projects.EnumerateTicketsAsync("p")) { }
        });
    }

    private static string PageJson(string? next, int number) => $$$"""
    {"data":{"data":[{"id":"t{{{number}}}","project_id":"p","board_id":"b","number":{{{number}}},"title":"T","description_html":null,"priority":"normal","position":0,"due_at":null,"started_at":null,"completed_at":null,"api_credential_id":null,"archived_at":null}],"current_page":{{{number}}},"last_page":2,"per_page":50,"total":2,"from":{{{number}}},"to":{{{number}}},"first_page_url":"https://api.example.test/api/v1/projects/p/tickets?page=1","last_page_url":"https://api.example.test/api/v1/projects/p/tickets?page=2","next_page_url":{{{(next is null ? "null" : "\"" + next + "\"")}}},"prev_page_url":null,"links":[]}}
    """;
}
