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

using Newfoundcodes.Okatana.Models;
using Newfoundcodes.Okatana.Requests;

namespace Okatana.Examples;

internal static class PublishReleaseNotes
{
    internal static async Task RunAsync()
    {
        using var client = ExampleEnvironment.CreateClient();

        var projectId = ExampleEnvironment.ProjectId;
        var version = Environment.GetEnvironmentVariable("RELEASE_VERSION") ?? "v2.8.0";
        var tickets = new List<Ticket>();

        await foreach (var ticket in client.Projects.EnumerateTicketsAsync(projectId, new ListTicketsOptions { PerPage = 200 }))
        {
            if (ticket.CompletedAt is not null)
            {
                tickets.Add(ticket);
            }
        }

        var html = "<h1>" + System.Net.WebUtility.HtmlEncode(version) + "</h1><ul>" + string.Join(string.Empty,
            tickets.Take(100).Select(t => $"<li>#{t.Number} {System.Net.WebUtility.HtmlEncode(t.Title)}</li>")) + "</ul>";
        var document = await client.Organizations.CreateDocumentAsync(ExampleEnvironment.OrganizationId, new CreateDocumentRequest
        {
            ProjectId = projectId,
            Title = $"Release notes {version}",
            Caption = "Generated from completed Okatana tickets.",
            ContentHtml = html,
            Status = DocumentStatus.Published,
            TagNames = ["release-notes", version]
        });

        Console.WriteLine($"Published {document.Title} ({document.Id}).");
    }
}
