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

/// <summary>Known authorization scopes from the pinned Okatana external API contract.</summary>
public static class OkatanaScopes
{
    public const string OrganizationRead = "organization:read";
    public const string ProjectsRead = "projects:read";
    public const string ProjectsWrite = "projects:write";
    public const string BoardsRead = "boards:read";
    public const string BoardsWrite = "boards:write";
    public const string TicketsRead = "tickets:read";
    public const string TicketsWrite = "tickets:write";
    public const string CommentsWrite = "comments:write";
    public const string AnalyticsRead = "analytics:read";
    public const string DocumentsRead = "documents:read";
    public const string DocumentsWrite = "documents:write";
    public const string DocumentCommentsWrite = "document_comments:write";
    public const string NotificationsWrite = "notifications:write";
    public const string All = "*";

    public static IReadOnlyList<string> Known { get; } =
    [
        OrganizationRead,
        ProjectsRead,
        ProjectsWrite,
        BoardsRead,
        BoardsWrite,
        TicketsRead,
        TicketsWrite,
        CommentsWrite,
        AnalyticsRead,
        DocumentsRead,
        DocumentsWrite,
        DocumentCommentsWrite,
        NotificationsWrite
    ];
}
