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

public sealed record OkatanaEndpoint(string Service, string MethodName, string HttpMethod, string Path, string Scope);

/// <summary>Machine-readable catalog of every operation in the pinned Okatana OpenAPI contract.</summary>
public static class EndpointCatalog
{
    public static IReadOnlyList<OkatanaEndpoint> All { get; } = new OkatanaEndpoint[]
    {
        new("Organizations", "GetAsync", "GET", "/organizations/{organization}", OkatanaScopes.OrganizationRead),
        new("Organizations", "ListProjectsAsync", "GET", "/organizations/{organization}/projects", OkatanaScopes.ProjectsRead),
        new("Organizations", "CreateProjectAsync", "POST", "/organizations/{organization}/projects", OkatanaScopes.ProjectsWrite),
        new("Projects", "GetAsync", "GET", "/projects/{project}", OkatanaScopes.ProjectsRead),
        new("Projects", "UpdateAsync", "PATCH", "/projects/{project}", OkatanaScopes.ProjectsWrite),
        new("Projects", "DeleteAsync", "DELETE", "/projects/{project}", OkatanaScopes.ProjectsWrite),
        new("Projects", "ListMembersAsync", "GET", "/projects/{project}/members", OkatanaScopes.ProjectsRead),
        new("Projects", "ListLabelsAsync", "GET", "/projects/{project}/labels", OkatanaScopes.ProjectsRead),
        new("Projects", "ListBoardsAsync", "GET", "/projects/{project}/boards", OkatanaScopes.BoardsRead),
        new("Projects", "CreateBoardAsync", "POST", "/projects/{project}/boards", OkatanaScopes.BoardsWrite),
        new("Projects", "ReorderBoardsAsync", "PUT", "/projects/{project}/boards/reorder", OkatanaScopes.BoardsWrite),
        new("Boards", "UpdateAsync", "PATCH", "/boards/{board}", OkatanaScopes.BoardsWrite),
        new("Boards", "DeleteAsync", "DELETE", "/boards/{board}", OkatanaScopes.BoardsWrite),
        new("Projects", "ListTicketsAsync", "GET", "/projects/{project}/tickets", OkatanaScopes.TicketsRead),
        new("Projects", "CreateTicketAsync", "POST", "/projects/{project}/tickets", OkatanaScopes.TicketsWrite),
        new("Projects", "ReorderTicketsAsync", "PUT", "/projects/{project}/tickets/reorder", OkatanaScopes.TicketsWrite),
        new("Projects", "GetAnalyticsAsync", "GET", "/projects/{project}/analytics", OkatanaScopes.AnalyticsRead),
        new("Tickets", "GetAsync", "GET", "/tickets/{ticket}", OkatanaScopes.TicketsRead),
        new("Tickets", "UpdateAsync", "PATCH", "/tickets/{ticket}", OkatanaScopes.TicketsWrite),
        new("Tickets", "DeleteAsync", "DELETE", "/tickets/{ticket}", OkatanaScopes.TicketsWrite),
        new("Tickets", "MoveAsync", "POST", "/tickets/{ticket}/move", OkatanaScopes.TicketsWrite),
        new("Tickets", "CreateCommentAsync", "POST", "/tickets/{ticket}/comments", OkatanaScopes.CommentsWrite),
        new("Organizations", "ListDocumentsAsync", "GET", "/organizations/{organization}/documents", OkatanaScopes.DocumentsRead),
        new("Organizations", "CreateDocumentAsync", "POST", "/organizations/{organization}/documents", OkatanaScopes.DocumentsWrite),
        new("Documents", "GetAsync", "GET", "/documents/{document}", OkatanaScopes.DocumentsRead),
        new("Documents", "UpdateAsync", "PATCH", "/documents/{document}", OkatanaScopes.DocumentsWrite),
        new("Documents", "DeleteAsync", "DELETE", "/documents/{document}", OkatanaScopes.DocumentsWrite),
        new("Documents", "CreateCommentAsync", "POST", "/documents/{document}/comments", OkatanaScopes.DocumentCommentsWrite),
        new("Organizations", "SendNotificationsAsync", "POST", "/organizations/{organization}/notifications", OkatanaScopes.NotificationsWrite),
        new("Projects", "ListTagsAsync", "GET", "/projects/{project}/tags", OkatanaScopes.ProjectsRead)
    };
}
