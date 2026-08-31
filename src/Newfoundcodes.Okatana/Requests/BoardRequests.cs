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

namespace Newfoundcodes.Okatana.Requests;

public sealed class CreateBoardRequest
{
    public required string Name { get; init; }
    private string? _color;
    internal bool ColorSpecified { get; private set; }
    public string? Color { get => _color; init { _color = value; ColorSpecified = true; } }
    private int? _wipLimit;
    internal bool WipLimitSpecified { get; private set; }
    public int? WipLimit { get => _wipLimit; init { _wipLimit = value; WipLimitSpecified = true; } }
    public bool? IsDone { get; init; }

    internal Dictionary<string, object?> ToPayload()
    {
        Validation.Required(Name, nameof(Name));
        Validation.MaxLength(Name, 120, nameof(Name));

        if (ColorSpecified)
        {
            Validation.MaxLength(Color, 32, nameof(Color));
        }

        if (WipLimitSpecified)
        {
            Validation.MinimumNullable(WipLimit, 1, nameof(WipLimit));
        }

        var p = new Dictionary<string, object?> { ["name"] = Name };
        if (ColorSpecified)
        {
            p["color"] = Color;
        }

        if (WipLimitSpecified)
        {
            p["wip_limit"] = WipLimit;
        }

        if (IsDone.HasValue)
        {
            p["is_done"] = IsDone.Value;
        }

        return p;
    }
}

public sealed class UpdateBoardRequest
{
    public string? Name { get; init; }
    private string? _color;
    internal bool ColorSpecified { get; private set; }
    public string? Color { get => _color; init { _color = value; ColorSpecified = true; } }
    private int? _wipLimit;
    internal bool WipLimitSpecified { get; private set; }
    public int? WipLimit { get => _wipLimit; init { _wipLimit = value; WipLimitSpecified = true; } }
    public bool? IsDone { get; init; }
    public bool? IsHidden { get; init; }

    internal Dictionary<string, object?> ToPayload()
    {
        Validation.MaxLength(Name, 120, nameof(Name));

        if (ColorSpecified)
        {
            Validation.MaxLength(Color, 32, nameof(Color));
        }

        if (WipLimitSpecified)
        {
            Validation.MinimumNullable(WipLimit, 1, nameof(WipLimit));
        }

        var p = new Dictionary<string, object?>();
        if (Name is not null)
        {
            p["name"] = Name;
        }

        if (ColorSpecified)
        {
            p["color"] = Color;
        }

        if (WipLimitSpecified)
        {
            p["wip_limit"] = WipLimit;
        }

        if (IsDone.HasValue)
        {
            p["is_done"] = IsDone.Value;
        }

        if (IsHidden.HasValue)
        {
            p["is_hidden"] = IsHidden.Value;
        }

        return p;
    }
}

public sealed class DeleteBoardRequest
{
    public string? MoveToBoardId { get; init; }
    internal Dictionary<string, object?> ToPayload() => MoveToBoardId is null ? [] : new() { ["move_to_board_id"] = MoveToBoardId };
}

public sealed class ReorderBoardsRequest
{
    public required IReadOnlyList<string> BoardIds { get; init; }
    internal Dictionary<string, object?> ToPayload()
    {
        Validation.Required(BoardIds, nameof(BoardIds));
        return new() { ["board_ids"] = BoardIds };
    }
}
