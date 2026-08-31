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
using Newfoundcodes.Okatana.Models;
using Newfoundcodes.Okatana.Requests;

namespace Newfoundcodes.Okatana.Tests;

public sealed class ServiceCoverageTests
{
    [Fact]
    public async Task EveryOpenApiOperationHasAnExecutableTypedMethod()
    {
        var handler = new TestHttpMessageHandler(Respond);
        using var client = new OkatanaClient(new HttpClient(handler), new OkatanaClientOptions { BaseUrl = "https://api.example.test", ApiKey = "oka_x.y", SafeReadRetries = 0 });

        await client.Organizations.GetAsync("org");
        await client.Organizations.ListProjectsAsync("org");
        await client.Organizations.CreateProjectAsync("org", new CreateProjectRequest { Name = "Project", Key = "P" });
        await client.Projects.GetAsync("project");
        await client.Projects.UpdateAsync("project", new UpdateProjectRequest { Name = "Renamed" });
        await client.Projects.DeleteAsync("project");
        await client.Projects.ListMembersAsync("project");
        await client.Projects.ListLabelsAsync("project");
        await client.Projects.ListBoardsAsync("project");
        await client.Projects.CreateBoardAsync("project", new CreateBoardRequest { Name = "Open" });
        await client.Projects.ReorderBoardsAsync("project", new ReorderBoardsRequest { BoardIds = ["board"] });
        await client.Boards.UpdateAsync("board", new UpdateBoardRequest { Name = "Open" });
        await client.Boards.DeleteAsync("board");
        await client.Projects.ListTicketsAsync("project");
        await client.Projects.CreateTicketAsync("project", new CreateTicketRequest { Title = "Ticket" });
        await client.Projects.ReorderTicketsAsync("project", new ReorderTicketsRequest { BoardId = "board", TicketIds = ["ticket"] });
        await client.Projects.GetAnalyticsAsync("project");
        await client.Tickets.GetAsync("ticket");
        await client.Tickets.UpdateAsync("ticket", new UpdateTicketRequest { Priority = TicketPriority.High });
        await client.Tickets.DeleteAsync("ticket");
        await client.Tickets.MoveAsync("ticket", new MoveTicketRequest { BoardId = "board" });
        await client.Tickets.CreateCommentAsync("ticket", new CreateTicketCommentRequest { BodyHtml = "<p>Done</p>" });
        await client.Organizations.ListDocumentsAsync("org");
        await client.Organizations.CreateDocumentAsync("org", new CreateDocumentRequest { Title = "Runbook" });
        await client.Documents.GetAsync("document");
        await client.Documents.UpdateAsync("document", new UpdateDocumentRequest { Status = DocumentStatus.Published });
        await client.Documents.DeleteAsync("document");
        await client.Documents.CreateCommentAsync("document", new CreateDocumentCommentRequest { BodyHtml = "<p>Reviewed</p>" });
        await client.Organizations.SendNotificationsAsync("org", new SendNotificationRequest { UserIds = ["user"], Title = "Release", Body = "Deployed" });
        await client.Projects.ListTagsAsync("project");

        Assert.Equal(30, handler.Requests.Count);

        var actual = handler.Requests.Select(x => $"{x.Method} {x.Uri.AbsolutePath.Replace("/api/v1", "", StringComparison.Ordinal)}").ToHashSet(StringComparer.Ordinal);
        var expected = EndpointCatalog.All.Select(x => $"{x.HttpMethod} {Resolve(x.Path)}").ToHashSet(StringComparer.Ordinal);

        Assert.True(actual.SetEquals(expected), $"Missing: {string.Join(", ", expected.Except(actual))}; Extra: {string.Join(", ", actual.Except(expected))}");
    }

    private static string Resolve(string path) => path
        .Replace("{organization}", "org", StringComparison.Ordinal)
        .Replace("{project}", "project", StringComparison.Ordinal)
        .Replace("{board}", "board", StringComparison.Ordinal)
        .Replace("{ticket}", "ticket", StringComparison.Ordinal)
        .Replace("{document}", "document", StringComparison.Ordinal);

    private static HttpResponseMessage Respond(HttpRequestMessage request, int _)
    {
        var path = request.RequestUri!.AbsolutePath;
        if (request.Method == HttpMethod.Delete || path.EndsWith("/tickets/reorder", StringComparison.Ordinal))
        {
            return TestHttpMessageHandler.NoContent();
        }

        if (path.EndsWith("/projects", StringComparison.Ordinal) && request.Method == HttpMethod.Get)
        {
            return TestHttpMessageHandler.Json("{\"data\":[]}");
        }

        if (path.EndsWith("/members", StringComparison.Ordinal) || path.EndsWith("/labels", StringComparison.Ordinal) || path.EndsWith("/tags", StringComparison.Ordinal))
        {
            return TestHttpMessageHandler.Json("{\"data\":[]}");
        }

        if (path.EndsWith("/boards", StringComparison.Ordinal) && request.Method == HttpMethod.Get)
        {
            return TestHttpMessageHandler.Json("{\"data\":[]}");
        }

        if (path.EndsWith("/boards/reorder", StringComparison.Ordinal))
        {
            return TestHttpMessageHandler.Json("{\"data\":[]}");
        }

        if (path.EndsWith("/tickets", StringComparison.Ordinal) && request.Method == HttpMethod.Get)
        {
            return TestHttpMessageHandler.Json(EmptyPage());
        }

        if (path.EndsWith("/documents", StringComparison.Ordinal) && request.Method == HttpMethod.Get)
        {
            return TestHttpMessageHandler.Json(EmptyPage());
        }

        if (path.EndsWith("/analytics", StringComparison.Ordinal))
        {
            return TestHttpMessageHandler.Json("{\"data\":{}}");
        }

        if (path.EndsWith("/comments", StringComparison.Ordinal))
        {
            return TestHttpMessageHandler.Json("{\"data\":{\"id\":\"comment\"}}", HttpStatusCode.Created);
        }

        if (path.EndsWith("/notifications", StringComparison.Ordinal))
        {
            return TestHttpMessageHandler.Json("{\"data\":{\"queued\":1}}", HttpStatusCode.Created);
        }

        if (path.Contains("/documents/", StringComparison.Ordinal) || (path.EndsWith("/documents", StringComparison.Ordinal) && request.Method == HttpMethod.Post))
        {
            return TestHttpMessageHandler.Json(DocumentJson(), request.Method == HttpMethod.Post ? HttpStatusCode.Created : HttpStatusCode.OK);
        }

        if (path.Contains("/tickets/", StringComparison.Ordinal) || (path.EndsWith("/tickets", StringComparison.Ordinal) && request.Method == HttpMethod.Post))
        {
            return TestHttpMessageHandler.Json(TicketJson(), request.Method == HttpMethod.Post ? HttpStatusCode.Created : HttpStatusCode.OK);
        }

        if (path.Contains("/boards/", StringComparison.Ordinal) || (path.EndsWith("/boards", StringComparison.Ordinal) && request.Method == HttpMethod.Post))
        {
            return TestHttpMessageHandler.Json(BoardJson(), request.Method == HttpMethod.Post ? HttpStatusCode.Created : HttpStatusCode.OK);
        }

        if (path.Contains("/projects/", StringComparison.Ordinal) || (path.EndsWith("/projects", StringComparison.Ordinal) && request.Method == HttpMethod.Post))
        {
            return TestHttpMessageHandler.Json(ProjectJson(), request.Method == HttpMethod.Post ? HttpStatusCode.Created : HttpStatusCode.OK);
        }

        if (path.Contains("/organizations/", StringComparison.Ordinal))
        {
            return TestHttpMessageHandler.Json("{\"data\":{\"id\":\"org\"}}");
        }

        throw new InvalidOperationException($"Unhandled test route: {request.Method} {path}");
    }

    private static string ProjectJson() => "{\"data\":{\"id\":\"project\",\"organization_id\":\"org\",\"name\":\"Project\",\"key\":\"P\",\"description\":null,\"archived_at\":null}}";
    private static string BoardJson() => "{\"data\":{\"id\":\"board\",\"project_id\":\"project\",\"name\":\"Open\",\"slug\":\"open\",\"position\":0,\"color\":null,\"wip_limit\":null,\"is_done\":false,\"is_hidden\":false}}";
    private static string TicketJson() => "{\"data\":{\"id\":\"ticket\",\"project_id\":\"project\",\"board_id\":\"board\",\"number\":1,\"title\":\"Ticket\",\"description_html\":null,\"priority\":\"normal\",\"position\":0,\"due_at\":null,\"started_at\":null,\"completed_at\":null,\"api_credential_id\":null,\"archived_at\":null}}";
    private static string DocumentJson() => "{\"data\":{\"id\":\"document\",\"organization_id\":\"org\",\"project_id\":null,\"author_id\":null,\"title\":\"Runbook\",\"caption\":null,\"content_html\":null,\"status\":\"draft\",\"api_credential_id\":null,\"published_at\":null,\"archived_at\":null,\"tags\":[],\"created_at\":\"2026-01-01T00:00:00Z\",\"updated_at\":\"2026-01-01T00:00:00Z\"}}";
    private static string EmptyPage() => "{\"data\":{\"data\":[],\"current_page\":1,\"last_page\":1,\"per_page\":50,\"total\":0,\"from\":null,\"to\":null,\"first_page_url\":null,\"last_page_url\":null,\"next_page_url\":null,\"prev_page_url\":null,\"links\":[]}}";
}
