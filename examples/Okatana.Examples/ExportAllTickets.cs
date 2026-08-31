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

internal static class ExportAllTickets
{
    internal static async Task RunAsync()
    {
        using var client = ExampleEnvironment.CreateClient();
        await using var output = new StreamWriter("tickets.csv", false, new System.Text.UTF8Encoding(false));

        await output.WriteLineAsync("number,title,priority,board_id,due_at,archived_at");
        await foreach (var ticket in client.Projects.EnumerateTicketsAsync(ExampleEnvironment.ProjectId, new ListTicketsOptions { PerPage = 200 }))
        {
            await output.WriteLineAsync(string.Join(",", new[]
            {
                ticket.Number.ToString(System.Globalization.CultureInfo.InvariantCulture),
                Csv(ticket.Title),
                ticket.Priority.ToString().ToLowerInvariant(),
                Csv(ticket.BoardId),
                Csv(ticket.DueAt?.ToString("O")),
                Csv(ticket.ArchivedAt?.ToString("O"))
            }));
        }

        Console.WriteLine("Exported tickets.csv");
    }

    private static string Csv(string? value)
    {
        var escaped = (value ?? string.Empty).Replace("\"", "\"\"", StringComparison.Ordinal);
        return "\"" + escaped + "\"";
    }
}
