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

internal static class ExternalTrackerSync
{
    internal static async Task RunAsync()
    {
        using var client = ExampleEnvironment.CreateClient();
        var externalId = Environment.GetEnvironmentVariable("EXTERNAL_TICKET_ID") ?? "GH-1842";
        var marker = $"[external:{externalId}]";
        var existing = await client.Projects.ListTicketsAsync(ExampleEnvironment.ProjectId, new ListTicketsOptions { Query = marker, PerPage = 100 });
        var ticket = existing.Items.FirstOrDefault(x => x.Title.Contains(marker, StringComparison.Ordinal));

        if (ticket is null)
        {
            ticket = await client.Projects.CreateTicketAsync(ExampleEnvironment.ProjectId, new CreateTicketRequest
            {
                BoardSlug = "open",
                Title = $"{marker} Reconcile payment webhook",
                DescriptionHtml = "<p>Mirrored from the external engineering tracker.</p>",
                Priority = TicketPriority.Normal
            });
            Console.WriteLine($"Created Okatana ticket #{ticket.Number} for {externalId}.");
        }
        else
        {
            ticket = await client.Tickets.UpdateAsync(ticket.Id, new UpdateTicketRequest { Priority = TicketPriority.High });
            Console.WriteLine($"Updated existing Okatana ticket #{ticket.Number} for {externalId}.");
        }
    }
}
