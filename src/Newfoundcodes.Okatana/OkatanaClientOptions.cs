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

namespace Newfoundcodes.Okatana;

/// <summary>Configuration for <see cref="OkatanaClient"/>.</summary>
public sealed class OkatanaClientOptions
{
    /// <summary>The absolute Okatana deployment URL. The SDK appends <c>/api/v1</c> unless already present.</summary>
    public required string BaseUrl { get; init; }

    /// <summary>The organization-scoped bearer API credential.</summary>
    public required string ApiKey { get; init; }

    /// <summary>Default request timeout. Defaults to 100 seconds.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(100);

    /// <summary>Default number of retries for safe GET requests. Defaults to 2.</summary>
    public int SafeReadRetries { get; init; } = 2;

    /// <summary>Initial retry delay for transient failures. Defaults to 250 ms.</summary>
    public TimeSpan InitialRetryDelay { get; init; } = TimeSpan.FromMilliseconds(250);

    /// <summary>Maximum retry delay. Defaults to 5 seconds.</summary>
    public TimeSpan MaximumRetryDelay { get; init; } = TimeSpan.FromSeconds(5);

    /// <summary>User-Agent product token used by the SDK.</summary>
    public string UserAgent { get; init; } = "Newfoundcodes.Okatana/1.0.0";
}
