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

using System.Runtime.CompilerServices;
using Newfoundcodes.Okatana.Internal;
using Newfoundcodes.Okatana.Models;
using Newfoundcodes.Okatana.Requests;

namespace Newfoundcodes.Okatana.Api;

public sealed class ProjectsApi
{
    private readonly OkatanaHttpTransport _transport;
    internal ProjectsApi(OkatanaHttpTransport transport) => _transport = transport;

    public Task<Project> GetAsync(string projectId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetDataAsync<Project>($"projects/{UrlUtilities.Escape(projectId)}", null, options, cancellationToken);

    public Task<Project> UpdateAsync(string projectId, UpdateProjectRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<Project>(HttpMethod.Patch, $"projects/{UrlUtilities.Escape(projectId)}", request.ToPayload(), options, cancellationToken);
    }

    public Task DeleteAsync(string projectId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.SendNoContentAsync(HttpMethod.Delete, $"projects/{UrlUtilities.Escape(projectId)}", null, options, cancellationToken);

    public Task<IReadOnlyList<ProjectMember>> ListMembersAsync(string projectId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetArrayAsync<ProjectMember>($"projects/{UrlUtilities.Escape(projectId)}/members", options, cancellationToken);

    public Task<IReadOnlyList<ProjectLabel>> ListLabelsAsync(string projectId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetArrayAsync<ProjectLabel>($"projects/{UrlUtilities.Escape(projectId)}/labels", options, cancellationToken);

    public Task<IReadOnlyList<ProjectTag>> ListTagsAsync(string projectId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetArrayAsync<ProjectTag>($"projects/{UrlUtilities.Escape(projectId)}/tags", options, cancellationToken);

    public Task<IReadOnlyList<Board>> ListBoardsAsync(string projectId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetArrayAsync<Board>($"projects/{UrlUtilities.Escape(projectId)}/boards", options, cancellationToken);

    public Task<Board> CreateBoardAsync(string projectId, CreateBoardRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<Board>(HttpMethod.Post, $"projects/{UrlUtilities.Escape(projectId)}/boards", request.ToPayload(), options, cancellationToken);
    }

    public Task<IReadOnlyList<Board>> ReorderBoardsAsync(string projectId, ReorderBoardsRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<IReadOnlyList<Board>>(HttpMethod.Put, $"projects/{UrlUtilities.Escape(projectId)}/boards/reorder", request.ToPayload(), options, cancellationToken);
    }

    public Task<OkatanaPage<Ticket>> ListTicketsAsync(string projectId, ListTicketsOptions? filters = null, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetPageAsync<Ticket>($"projects/{UrlUtilities.Escape(projectId)}/tickets", filters?.ToQuery(), options, cancellationToken);

    public async IAsyncEnumerable<Ticket> EnumerateTicketsAsync(string projectId, ListTicketsOptions? filters = null, OkatanaRequestOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var page = await ListTicketsAsync(projectId, filters, options, cancellationToken).ConfigureAwait(false);
        while (true)
        {
            foreach (var item in page.Items)
            {
                yield return item;
            }

            if (string.IsNullOrWhiteSpace(page.NextPageUrl))
            {
                yield break;
            }

            page = await _transport.GetNextPageAsync<Ticket>(page.NextPageUrl, options, cancellationToken).ConfigureAwait(false);
        }
    }

    public Task<Ticket> CreateTicketAsync(string projectId, CreateTicketRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<Ticket>(HttpMethod.Post, $"projects/{UrlUtilities.Escape(projectId)}/tickets", request.ToPayload(), options, cancellationToken);
    }

    public Task ReorderTicketsAsync(string projectId, ReorderTicketsRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendNoContentAsync(HttpMethod.Put, $"projects/{UrlUtilities.Escape(projectId)}/tickets/reorder", request.ToPayload(), options, cancellationToken);
    }

    public Task<ProjectAnalytics> GetAnalyticsAsync(string projectId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetDataAsync<ProjectAnalytics>($"projects/{UrlUtilities.Escape(projectId)}/analytics", null, options, cancellationToken);
}
