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

public sealed class OrganizationsApi
{
    private readonly OkatanaHttpTransport _transport;
    internal OrganizationsApi(OkatanaHttpTransport transport) => _transport = transport;

    public Task<Organization> GetAsync(string organizationId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetDataAsync<Organization>($"organizations/{UrlUtilities.Escape(organizationId)}", null, options, cancellationToken);

    public Task<IReadOnlyList<Project>> ListProjectsAsync(string organizationId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetArrayAsync<Project>($"organizations/{UrlUtilities.Escape(organizationId)}/projects", options, cancellationToken);

    public Task<Project> CreateProjectAsync(string organizationId, CreateProjectRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<Project>(HttpMethod.Post, $"organizations/{UrlUtilities.Escape(organizationId)}/projects", request.ToPayload(), options, cancellationToken);
    }

    public Task<OkatanaPage<Document>> ListDocumentsAsync(string organizationId, ListDocumentsOptions? filters = null, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetPageAsync<Document>($"organizations/{UrlUtilities.Escape(organizationId)}/documents", filters?.ToQuery(), options, cancellationToken);

    public async IAsyncEnumerable<Document> EnumerateDocumentsAsync(string organizationId, ListDocumentsOptions? filters = null, OkatanaRequestOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var page = await ListDocumentsAsync(organizationId, filters, options, cancellationToken).ConfigureAwait(false);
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

            page = await _transport.GetNextPageAsync<Document>(page.NextPageUrl, options, cancellationToken).ConfigureAwait(false);
        }
    }

    public Task<Document> CreateDocumentAsync(string organizationId, CreateDocumentRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<Document>(HttpMethod.Post, $"organizations/{UrlUtilities.Escape(organizationId)}/documents", request.ToPayload(), options, cancellationToken);
    }

    public Task<NotificationBatchResult> SendNotificationsAsync(string organizationId, SendNotificationRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<NotificationBatchResult>(HttpMethod.Post, $"organizations/{UrlUtilities.Escape(organizationId)}/notifications", request.ToPayload(), options, cancellationToken);
    }
}
