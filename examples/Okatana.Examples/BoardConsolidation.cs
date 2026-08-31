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

using Newfoundcodes.Okatana.Requests;

namespace Okatana.Examples;

internal static class BoardConsolidation
{
    internal static async Task RunAsync()
    {
        using var client = ExampleEnvironment.CreateClient();
        var projectId = ExampleEnvironment.ProjectId;
        var boards = await client.Projects.ListBoardsAsync(projectId);
        var source = boards.First(b => b.Slug.Equals("hold", StringComparison.OrdinalIgnoreCase));
        var target = boards.First(b => b.Slug.Equals("open", StringComparison.OrdinalIgnoreCase));

        var moved = 0;
        while (true)
        {
            var page = await client.Projects.ListTicketsAsync(projectId, new ListTicketsOptions
            {
                BoardId = source.Id,
                PerPage = 200
            });

            if (page.Items.Count == 0)
            {
                break;
            }

            foreach (var ticket in page.Items)
            {
                await client.Tickets.MoveAsync(ticket.Id, new MoveTicketRequest { BoardId = target.Id });
                moved++;
            }
        }

        await client.Boards.DeleteAsync(source.Id, new DeleteBoardRequest { MoveToBoardId = target.Id });
        Console.WriteLine($"Consolidated {moved} tickets from {source.Name} into {target.Name}.");
    }
}
