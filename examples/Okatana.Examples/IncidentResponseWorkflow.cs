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

internal static class IncidentResponseWorkflow
{
    internal static async Task RunAsync()
    {
        using var client = ExampleEnvironment.CreateClient();

        var projectId = ExampleEnvironment.ProjectId;
        var incidentId = Environment.GetEnvironmentVariable("INCIDENT_ID") ?? $"INC-{DateTimeOffset.UtcNow:yyyyMMddHHmm}";
        var ticket = await client.Projects.CreateTicketAsync(projectId, new CreateTicketRequest
        {
            BoardSlug = "open",
            Title = $"[{incidentId}] Production checkout failure",
            Priority = TicketPriority.Critical,
            DescriptionHtml = "<p>Automated alert: checkout error rate breached the production threshold.</p>"
        });

        var boards = await client.Projects.ListBoardsAsync(projectId);
        var active = boards.FirstOrDefault(b => b.Slug is "in-progress" or "in_progress") ?? boards.First(b => !b.IsDone);

        await client.Tickets.MoveAsync(ticket.Id, new MoveTicketRequest { BoardId = active.Id, Position = 0 });
        await client.Tickets.CreateCommentAsync(ticket.Id, new CreateTicketCommentRequest
        {
            BodyHtml = "<p>Incident automation attached monitoring context and assigned the response workflow.</p>"
        });

        Console.WriteLine($"Incident ticket #{ticket.Number} created and moved to {active.Name}.");
    }
}
