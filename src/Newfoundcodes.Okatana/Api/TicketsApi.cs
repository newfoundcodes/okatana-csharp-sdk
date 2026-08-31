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

public sealed class TicketsApi
{
    private readonly OkatanaHttpTransport _transport;
    internal TicketsApi(OkatanaHttpTransport transport) => _transport = transport;

    public Task<Ticket> GetAsync(string ticketId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.GetDataAsync<Ticket>($"tickets/{UrlUtilities.Escape(ticketId)}", null, options, cancellationToken);

    public Task<Ticket> UpdateAsync(string ticketId, UpdateTicketRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<Ticket>(HttpMethod.Patch, $"tickets/{UrlUtilities.Escape(ticketId)}", request.ToPayload(), options, cancellationToken);
    }

    public Task DeleteAsync(string ticketId, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
        => _transport.SendNoContentAsync(HttpMethod.Delete, $"tickets/{UrlUtilities.Escape(ticketId)}", null, options, cancellationToken);

    public Task<Ticket> MoveAsync(string ticketId, MoveTicketRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<Ticket>(HttpMethod.Post, $"tickets/{UrlUtilities.Escape(ticketId)}/move", request.ToPayload(), options, cancellationToken);
    }

    public Task<TicketComment> CreateCommentAsync(string ticketId, CreateTicketCommentRequest request, OkatanaRequestOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendDataAsync<TicketComment>(HttpMethod.Post, $"tickets/{UrlUtilities.Escape(ticketId)}/comments", request.ToPayload(), options, cancellationToken);
    }
}
