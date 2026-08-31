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

using System.Text.RegularExpressions;

namespace Newfoundcodes.Okatana.Tests;

public sealed partial class EndpointCoverageTests
{
    [Fact]
    public void EndpointCatalogMatchesPinnedOpenApi()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "resources", "openapi.yaml");
        var operations = new HashSet<string>(StringComparer.Ordinal);
        string? currentPath = null;

        foreach (var line in File.ReadLines(path))
        {
            var pathMatch = PathLine().Match(line);
            if (pathMatch.Success)
            {
                currentPath = pathMatch.Groups[1].Value;
                continue;
            }

            var methodMatch = MethodLine().Match(line);
            if (currentPath is not null && methodMatch.Success)
            {
                operations.Add($"{methodMatch.Groups[1].Value.ToUpperInvariant()} {currentPath}");
            }
        }

        var catalog = EndpointCatalog.All.Select(x => $"{x.HttpMethod} {x.Path}").ToHashSet(StringComparer.Ordinal);
        Assert.Equal(30, operations.Count);
        Assert.Equal(30, catalog.Count);
        Assert.True(operations.SetEquals(catalog), $"OpenAPI-only: {string.Join(", ", operations.Except(catalog))}; SDK-only: {string.Join(", ", catalog.Except(operations))}");
    }

    [GeneratedRegex(@"^  (/[^:]+):\s*$")]
    private static partial Regex PathLine();

    [GeneratedRegex(@"^    (get|post|put|patch|delete):\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex MethodLine();
}
