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

using Newfoundcodes.Okatana.Exceptions;

namespace Newfoundcodes.Okatana.Requests;

public sealed class CreateProjectRequest
{
    public required string Name { get; init; }
    public required string Key { get; init; }

    private string? _description;
    internal bool DescriptionSpecified { get; private set; }
    public string? Description { get => _description; init { _description = value; DescriptionSpecified = true; } }

    internal Dictionary<string, object?> ToPayload()
    {
        Validation.Required(Name, nameof(Name));
        Validation.Required(Key, nameof(Key));
        Validation.MaxLength(Name, 180, nameof(Name));
        Validation.MaxLength(Key, 12, nameof(Key));

        if (DescriptionSpecified)
        {
            Validation.MaxLength(Description, 5000, nameof(Description));
        }

        var p = new Dictionary<string, object?> { ["name"] = Name, ["key"] = Key };
        if (DescriptionSpecified)
        {
            p["description"] = Description;
        }

        return p;
    }
}

public sealed class UpdateProjectRequest
{
    public string? Name { get; init; }
    private string? _description;
    internal bool DescriptionSpecified { get; private set; }
    public string? Description { get => _description; init { _description = value; DescriptionSpecified = true; } }
    public bool? Archived { get; init; }

    internal Dictionary<string, object?> ToPayload()
    {
        Validation.MaxLength(Name, 180, nameof(Name));
        if (DescriptionSpecified)
        {
            Validation.MaxLength(Description, 5000, nameof(Description));
        }

        var p = new Dictionary<string, object?>();
        if (Name is not null)
        {
            p["name"] = Name;
        }

        if (DescriptionSpecified)
        {
            p["description"] = Description;
        }

        if (Archived.HasValue)
        {
            p["archived"] = Archived.Value;
        }

        return p;
    }
}
