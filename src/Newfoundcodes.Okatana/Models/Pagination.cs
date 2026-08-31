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

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Newfoundcodes.Okatana.Models;

public sealed record PaginationLink
{
    [JsonPropertyName("url")] public string? Url { get; init; }
    [JsonPropertyName("label")] public string? Label { get; init; }
    [JsonPropertyName("active")] public bool Active { get; init; }
}

public sealed record OkatanaPage<T>
{
    [JsonPropertyName("data")] public IReadOnlyList<T> Items { get; init; } = [];
    [JsonPropertyName("current_page")] public int CurrentPage { get; init; }
    [JsonPropertyName("last_page")] public int LastPage { get; init; }
    [JsonPropertyName("per_page")] public int PerPage { get; init; }
    [JsonPropertyName("total")] public int Total { get; init; }
    [JsonPropertyName("from")] public int? From { get; init; }
    [JsonPropertyName("to")] public int? To { get; init; }
    [JsonPropertyName("first_page_url")] public string? FirstPageUrl { get; init; }
    [JsonPropertyName("last_page_url")] public string? LastPageUrl { get; init; }
    [JsonPropertyName("next_page_url")] public string? NextPageUrl { get; init; }
    [JsonPropertyName("prev_page_url")] public string? PreviousPageUrl { get; init; }
    [JsonPropertyName("links")] public IReadOnlyList<PaginationLink> Links { get; init; } = [];
    [JsonExtensionData] public Dictionary<string, JsonElement> Extra { get; init; } = [];
}
