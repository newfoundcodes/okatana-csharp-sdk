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

using Newfoundcodes.Okatana.Models;

namespace Newfoundcodes.Okatana.Requests;

public sealed class ListTicketsOptions
{
    public string? BoardId { get; init; }
    public string? Query { get; init; }
    public int? PerPage { get; init; }

    internal Dictionary<string, string?> ToQuery()
    {
        Validation.RangeNullable(PerPage, 1, 200, nameof(PerPage));
        return new()
        {
            ["board_id"] = BoardId,
            ["q"] = Query,
            ["per_page"] = PerPage?.ToString(System.Globalization.CultureInfo.InvariantCulture)
        };
    }
}

public sealed class CreateTicketRequest
{
    public string? BoardId { get; init; }
    public string? BoardSlug { get; init; }
    public required string Title { get; init; }
    private string? _descriptionHtml;
    internal bool DescriptionHtmlSpecified { get; private set; }
    public string? DescriptionHtml { get => _descriptionHtml; init { _descriptionHtml = value; DescriptionHtmlSpecified = true; } }
    public TicketPriority? Priority { get; init; }
    private DateTimeOffset? _dueAt;
    internal bool DueAtSpecified { get; private set; }
    public DateTimeOffset? DueAt { get => _dueAt; init { _dueAt = value; DueAtSpecified = true; } }
    public IReadOnlyList<string>? AssigneeIds { get; init; }
    public IReadOnlyList<string>? LabelIds { get; init; }

    internal Dictionary<string, object?> ToPayload()
    {
        Validation.Required(Title, nameof(Title));
        Validation.MaxLength(Title, 500, nameof(Title));

        if (DescriptionHtmlSpecified)
        {
            Validation.MaxLength(DescriptionHtml, 200000, nameof(DescriptionHtml));
        }

        var p = new Dictionary<string, object?> { ["title"] = Title };
        if (BoardId is not null)
        {
            p["board_id"] = BoardId;
        }

        if (BoardSlug is not null)
        {
            p["board_slug"] = BoardSlug;
        }

        if (DescriptionHtmlSpecified)
        {
            p["description_html"] = DescriptionHtml;
        }

        if (Priority.HasValue)
        {
            p["priority"] = Priority.Value;
        }

        if (DueAtSpecified)
        {
            p["due_at"] = DueAt;
        }

        if (AssigneeIds is not null)
        {
            p["assignee_ids"] = AssigneeIds;
        }

        if (LabelIds is not null)
        {
            p["label_ids"] = LabelIds;
        }

        return p;
    }
}

public sealed class UpdateTicketRequest
{
    public string? Title { get; init; }
    private string? _descriptionHtml;
    internal bool DescriptionHtmlSpecified { get; private set; }
    public string? DescriptionHtml { get => _descriptionHtml; init { _descriptionHtml = value; DescriptionHtmlSpecified = true; } }
    public TicketPriority? Priority { get; init; }
    private DateTimeOffset? _dueAt;
    internal bool DueAtSpecified { get; private set; }
    public DateTimeOffset? DueAt { get => _dueAt; init { _dueAt = value; DueAtSpecified = true; } }
    public IReadOnlyList<string>? AssigneeIds { get; init; }
    public IReadOnlyList<string>? LabelIds { get; init; }
    public bool? Archived { get; init; }

    internal Dictionary<string, object?> ToPayload()
    {
        Validation.MaxLength(Title, 500, nameof(Title));
        if (DescriptionHtmlSpecified)
        {
            Validation.MaxLength(DescriptionHtml, 200000, nameof(DescriptionHtml));
        }

        var p = new Dictionary<string, object?>();
        if (Title is not null)
        {
            p["title"] = Title;
        }

        if (DescriptionHtmlSpecified)
        {
            p["description_html"] = DescriptionHtml;
        }

        if (Priority.HasValue)
        {
            p["priority"] = Priority.Value;
        }

        if (DueAtSpecified)
        {
            p["due_at"] = DueAt;
        }

        if (AssigneeIds is not null)
        {
            p["assignee_ids"] = AssigneeIds;
        }

        if (LabelIds is not null)
        {
            p["label_ids"] = LabelIds;
        }

        if (Archived.HasValue)
        {
            p["archived"] = Archived.Value;
        }

        return p;
    }
}

public sealed class ReorderTicketsRequest
{
    public required string BoardId { get; init; }
    public required IReadOnlyList<string> TicketIds { get; init; }
    internal Dictionary<string, object?> ToPayload()
    {
        Validation.Required(BoardId, nameof(BoardId));
        Validation.Required(TicketIds, nameof(TicketIds));

        return new() { ["board_id"] = BoardId, ["ticket_ids"] = TicketIds };
    }
}

public sealed class MoveTicketRequest
{
    public required string BoardId { get; init; }
    public int? Position { get; init; }
    internal Dictionary<string, object?> ToPayload()
    {
        Validation.Required(BoardId, nameof(BoardId));
        if (Position is < 0)
        {
            throw new Newfoundcodes.Okatana.Exceptions.OkatanaRequestValidationException("Position must be greater than or equal to 0.");
        }

        var p = new Dictionary<string, object?> { ["board_id"] = BoardId };
        if (Position.HasValue)
        {
            p["position"] = Position.Value;
        }

        return p;
    }
}

public sealed class CreateTicketCommentRequest
{
    public required string BodyHtml { get; init; }
    internal Dictionary<string, object?> ToPayload()
    {
        Validation.Required(BodyHtml, nameof(BodyHtml));
        Validation.MaxLength(BodyHtml, 200000, nameof(BodyHtml));

        return new() { ["body_html"] = BodyHtml };
    }
}
