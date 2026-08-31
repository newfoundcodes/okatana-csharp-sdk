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

using Newfoundcodes.Okatana;

namespace Okatana.Examples;

internal static class ExampleEnvironment
{
    internal static OkatanaClient CreateClient() => new(new OkatanaClientOptions
    {
        BaseUrl = Required("OKATANA_URL"),
        ApiKey = Required("OKATANA_API_KEY"),
        SafeReadRetries = 2
    });

    internal static string OrganizationId => Required("OKATANA_ORGANIZATION_ID");
    internal static string ProjectId => Required("OKATANA_PROJECT_ID");

    internal static string Required(string name) => Environment.GetEnvironmentVariable(name)
        ?? throw new InvalidOperationException($"Environment variable {name} is required.");
}
