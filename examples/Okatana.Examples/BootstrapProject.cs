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

internal static class BootstrapProject
{
    internal static async Task RunAsync()
    {
        using var client = ExampleEnvironment.CreateClient();
        var project = await client.Organizations.CreateProjectAsync(ExampleEnvironment.OrganizationId, new CreateProjectRequest
        {
            Name = "Payments Platform",
            Key = "PAY" + Random.Shared.Next(1000, 9999).ToString(),
            Description = "Workstream provisioned by platform automation."
        });

        // Okatana creates the default workflow boards with the project. Discover them
        // by their stable, project-local slugs instead of creating duplicates.
        var boards = await client.Projects.ListBoardsAsync(project.Id);
        var open = boards.First(b => b.Slug.Equals("open", StringComparison.OrdinalIgnoreCase));
        var hold = boards.First(b => b.Slug.Equals("hold", StringComparison.OrdinalIgnoreCase));
        var progress = boards.First(b => b.Slug is "in-progress" or "in_progress");
        var pullRequest = boards.First(b => b.Slug is "pull-request" or "pull_request");
        var deployed = boards.First(b => b.Slug.Equals("deployed", StringComparison.OrdinalIgnoreCase));

        open = await client.Boards.UpdateAsync(open.Id, new UpdateBoardRequest { Color = "#64748b" });
        progress = await client.Boards.UpdateAsync(progress.Id, new UpdateBoardRequest { Color = "#3b82f6", WipLimit = 8 });
        pullRequest = await client.Boards.UpdateAsync(pullRequest.Id, new UpdateBoardRequest { Color = "#a855f7", WipLimit = 5 });
        deployed = await client.Boards.UpdateAsync(deployed.Id, new UpdateBoardRequest { Color = "#22c55e", IsDone = true });

        var securityReview = await client.Projects.CreateBoardAsync(project.Id, new CreateBoardRequest
        {
            Name = "Security Review",
            Color = "#f59e0b",
            WipLimit = 3
        });

        await client.Projects.ReorderBoardsAsync(project.Id, new ReorderBoardsRequest
        {
            BoardIds = [open.Id, hold.Id, progress.Id, pullRequest.Id, securityReview.Id, deployed.Id]
        });

        Console.WriteLine($"Provisioned {project.Key}: {project.Id}");
        Console.WriteLine($"Configured {boards.Count} default boards and added {securityReview.Name}.");
    }
}
