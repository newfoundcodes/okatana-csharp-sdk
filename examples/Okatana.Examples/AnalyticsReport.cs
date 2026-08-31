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

namespace Okatana.Examples;

internal static class AnalyticsReport
{
    internal static async Task RunAsync()
    {
        using var client = ExampleEnvironment.CreateClient();
        var analytics = await client.Projects.GetAnalyticsAsync(ExampleEnvironment.ProjectId);

        Console.WriteLine($"Total: {analytics.Total?.ToString() ?? "n/a"}");
        Console.WriteLine($"Done: {analytics.Done?.ToString() ?? "n/a"}");
        Console.WriteLine($"Open: {analytics.Open?.ToString() ?? "n/a"}");
        Console.WriteLine($"Overdue: {analytics.Overdue?.ToString() ?? "n/a"}");
        Console.WriteLine($"Completion: {analytics.CompletionPercentage?.ToString("0.##") ?? "n/a"}%");

        foreach (var board in analytics.ByBoard ?? [])
        {
            Console.WriteLine($"{board.BoardName ?? board.BoardId}: {board.Count?.ToString() ?? "n/a"}");
        }
    }
}
