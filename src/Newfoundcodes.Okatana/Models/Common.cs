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

public abstract record OkatanaModel
{
    [JsonExtensionData]
    public Dictionary<string, JsonElement> Extra { get; init; } = [];
}

public sealed record Organization : OkatanaModel
{
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("slug")] public string? Slug { get; init; }
}

public sealed record ProjectMember : OkatanaModel
{
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("email")] public string? Email { get; init; }
    [JsonPropertyName("role")] public string? Role { get; init; }
}

public sealed record ProjectLabel : OkatanaModel
{
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("color")] public string? Color { get; init; }
}

public sealed record ProjectTag : OkatanaModel
{
    [JsonPropertyName("id")] public string? Id { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;
    [JsonPropertyName("ticket_count")] public int? TicketCount { get; init; }
}

public sealed record TicketComment : OkatanaModel
{
    [JsonPropertyName("id")] public string? Id { get; init; }
    [JsonPropertyName("ticket_id")] public string? TicketId { get; init; }
    [JsonPropertyName("body_html")] public string? BodyHtml { get; init; }
    [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; init; }
}

public sealed record DocumentComment : OkatanaModel
{
    [JsonPropertyName("id")] public string? Id { get; init; }
    [JsonPropertyName("document_id")] public string? DocumentId { get; init; }
    [JsonPropertyName("body_html")] public string? BodyHtml { get; init; }
    [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; init; }
}

public sealed record BoardAnalytics : OkatanaModel
{
    [JsonPropertyName("board_id")] public string? BoardId { get; init; }
    [JsonPropertyName("board_name")] public string? BoardName { get; init; }
    [JsonPropertyName("count")] public int? Count { get; init; }
    [JsonPropertyName("done")] public bool? Done { get; init; }
}

public sealed record ProjectAnalytics : OkatanaModel
{
    [JsonPropertyName("total")] public int? Total { get; init; }
    [JsonPropertyName("done")] public int? Done { get; init; }
    [JsonPropertyName("open")] public int? Open { get; init; }
    [JsonPropertyName("overdue")] public int? Overdue { get; init; }
    [JsonPropertyName("completion_percentage")] public double? CompletionPercentage { get; init; }
    [JsonPropertyName("by_board")] public IReadOnlyList<BoardAnalytics>? ByBoard { get; init; }
}

public sealed record NotificationBatchResult : OkatanaModel
{
    [JsonPropertyName("queued")] public int? Queued { get; init; }
    [JsonPropertyName("sent")] public int? Sent { get; init; }
    [JsonPropertyName("notification_ids")] public IReadOnlyList<string>? NotificationIds { get; init; }
}
