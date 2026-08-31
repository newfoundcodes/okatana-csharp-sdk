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

using Newfoundcodes.Okatana.Internal;
using Newfoundcodes.Okatana.Models;
using Newfoundcodes.Okatana.Requests;

namespace Newfoundcodes.Okatana.Api;

public sealed class DocumentsApi
{
    private readonly OkatanaHttpTransport _transport;
    internal DocumentsApi(OkatanaHttpTransport transport) => _transport = transport;

    public Task<Document> GetAsync(string documentId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetDataAsync<Document>($"documents/{UrlUtilities.Escape(documentId)}", null, options, cancellationToken);

    public Task<Document> UpdateAsync(string documentId, UpdateDocumentRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<Document>(HttpMethod.Patch, $"documents/{UrlUtilities.Escape(documentId)}", request.ToPayload(), options, cancellationToken);
    }

    public Task DeleteAsync(string documentId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.SendNoContentAsync(HttpMethod.Delete, $"documents/{UrlUtilities.Escape(documentId)}", null, options, cancellationToken);

    public Task<DocumentComment> CreateCommentAsync(string documentId, CreateDocumentCommentRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<DocumentComment>(HttpMethod.Post, $"documents/{UrlUtilities.Escape(documentId)}/comments", request.ToPayload(), options, cancellationToken);
    }
}
