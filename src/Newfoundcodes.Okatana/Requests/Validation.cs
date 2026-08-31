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

internal static class Validation
{
    public static void Required<T>(T? value, string name) where T : class
    {
        if (value is null)
        {
            throw new OkatanaRequestValidationException($"{name} is required.");
        }
    }

    public static void MaxLength(string? value, int max, string name)
    {
        if (value is not null && value.Length > max)
        {
            throw new OkatanaRequestValidationException($"{name} must contain at most {max} characters.");
        }
    }

    public static void MinimumNullable(int? value, int min, string name)
    {
        if (value.HasValue && value.Value < min)
        {
            throw new OkatanaRequestValidationException($"{name} must be greater than or equal to {min}.");
        }
    }

    public static void RangeNullable(int? value, int min, int max, string name)
    {
        if (value.HasValue && (value.Value < min || value.Value > max))
        {
            throw new OkatanaRequestValidationException($"{name} must be between {min} and {max}.");
        }
    }

    public static void MaxItems<T>(IReadOnlyCollection<T>? values, int max, string name)
    {
        if (values is not null && values.Count > max)
        {
            throw new OkatanaRequestValidationException($"{name} may contain at most {max} items.");
        }
    }

    public static void RangeCount<T>(IReadOnlyCollection<T> values, int min, int max, string name)
    {
        if (values.Count < min || values.Count > max)
        {
            throw new OkatanaRequestValidationException($"{name} must contain between {min} and {max} items.");
        }
    }

    public static void MaxEachLength(IReadOnlyCollection<string>? values, int max, string name)
    {
        if (values is null)
        {
            return;
        }

        foreach (var value in values)
        {
            MaxLength(value, max, name);
        }
    }
}
