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

using System.Text.Json;
using Newfoundcodes.Okatana.Requests;

namespace Newfoundcodes.Okatana.Tests;

public sealed class SerializationTests
{
    [Fact]
    public async Task PatchDistinguishesExplicitNullFromOmission()
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{\"data\":{\"id\":\"p\",\"organization_id\":\"o\",\"name\":\"P\",\"key\":\"P\",\"description\":null,\"archived_at\":null}}"));
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_x.y" });

        await client.Projects.UpdateAsync("p", new UpdateProjectRequest());
        await client.Projects.UpdateAsync("p", new UpdateProjectRequest { Description = null });

        using var omitted = JsonDocument.Parse(handler.Requests[0].Body!);
        using var explicitNull = JsonDocument.Parse(handler.Requests[1].Body!);

        Assert.False(omitted.RootElement.TryGetProperty("description", out _));
        Assert.Equal(JsonValueKind.Null, explicitNull.RootElement.GetProperty("description").ValueKind);
    }

    [Fact]
    public async Task UsesSnakeCaseAndLowercaseEnums()
    {
        var handler = new TestHttpMessageHandler((_, _) => TestHttpMessageHandler.Json("{\"data\":{\"id\":\"t\",\"project_id\":\"p\",\"board_id\":\"b\",\"number\":1,\"title\":\"T\",\"description_html\":null,\"priority\":\"critical\",\"position\":0,\"due_at\":null,\"started_at\":null,\"completed_at\":null,\"api_credential_id\":null,\"archived_at\":null}}"));
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_x.y" });

        await client.Projects.CreateTicketAsync("p", new CreateTicketRequest { Title = "T", DescriptionHtml = "<p>x</p>", Priority = Newfoundcodes.Okatana.Models.TicketPriority.Critical });

        using var json = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal("<p>x</p>", json.RootElement.GetProperty("description_html").GetString());
        Assert.Equal("critical", json.RootElement.GetProperty("priority").GetString());
    }
}
