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

internal static class Program
{
    private static readonly IReadOnlyDictionary<string, Func<Task>> Scenarios = new Dictionary<string, Func<Task>>(StringComparer.OrdinalIgnoreCase)
    {
        ["bootstrap-project"] = BootstrapProject.RunAsync,
        ["ci-cd-release"] = CiCdReleaseWorkflow.RunAsync,
        ["incident-response"] = IncidentResponseWorkflow.RunAsync,
        ["document-publishing"] = DocumentPublishingPipeline.RunAsync,
        ["analytics-report"] = AnalyticsReport.RunAsync,
        ["export-tickets"] = ExportAllTickets.RunAsync,
        ["external-tracker-sync"] = ExternalTrackerSync.RunAsync,
        ["custom-http-client"] = CustomHttpClient.RunAsync,
        ["board-consolidation"] = BoardConsolidation.RunAsync,
        ["publish-release-notes"] = PublishReleaseNotes.RunAsync
    };

    public static async Task<int> Main(string[] args)
    {
        if (args.Length == 1 && string.Equals(args[0], "all", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var kvp in Scenarios)
            {
                Console.WriteLine($"\n>>> Running {kvp.Key}...");
                await kvp.Value();
            }
            return 0;
        }

        if (args.Length != 1 || !Scenarios.TryGetValue(args[0], out var scenario))
        {
            Console.Error.WriteLine("Usage: dotnet run --project examples/Okatana.Examples -- <scenario>");
            Console.Error.WriteLine("Scenarios: all, " + string.Join(", ", Scenarios.Keys));
            return 2;
        }

        await scenario();
        return 0;
    }
}
