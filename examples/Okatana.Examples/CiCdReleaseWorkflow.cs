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

internal static class CiCdReleaseWorkflow
{
    internal static async Task RunAsync()
    {
        using var client = ExampleEnvironment.CreateClient();
        var projectId = ExampleEnvironment.ProjectId;
        var version = Environment.GetEnvironmentVariable("RELEASE_VERSION") ?? "v2.8.0";
        var marker = $"[release:{version}]";

        var page = await client.Projects.ListTicketsAsync(projectId, new ListTicketsOptions { Query = marker, PerPage = 50 });
        var ticket = page.Items.FirstOrDefault(t => t.Title.Contains(marker, StringComparison.Ordinal)) ?? await client.Projects.CreateTicketAsync(projectId, new CreateTicketRequest
            {
                BoardSlug = "open",
                Title = $"{marker} Deploy {version}",
                DescriptionHtml = $"<p>Automated deployment tracking ticket for <strong>{version}</strong>.</p>",
                Priority = TicketPriority.High
            });

        var boards = await client.Projects.ListBoardsAsync(projectId);
        var deployed = boards.First(b => b.Slug.Equals("deployed", StringComparison.OrdinalIgnoreCase));

        ticket = await client.Tickets.MoveAsync(ticket.Id, new MoveTicketRequest { BoardId = deployed.Id });
        await client.Tickets.CreateCommentAsync(ticket.Id, new CreateTicketCommentRequest
        {
            BodyHtml = $"<p>Deployment completed by CI at {DateTimeOffset.UtcNow:O}.</p>"
        });

        Console.WriteLine($"Release {version} recorded in ticket #{ticket.Number}.");
    }
}
