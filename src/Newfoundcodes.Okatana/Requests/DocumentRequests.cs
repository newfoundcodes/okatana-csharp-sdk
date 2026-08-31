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

public sealed class ListDocumentsOptions
{
    public string? ProjectId { get; init; }
    public DocumentStatus? Status { get; init; }
    public string? Query { get; init; }
    public IReadOnlyList<string>? Tags { get; init; }
    public int? PerPage { get; init; }

    internal Dictionary<string, string?> ToQuery()
    {
        Validation.RangeNullable(PerPage, 1, 200, nameof(PerPage));
        return new()
        {
            ["project_id"] = ProjectId,
            ["status"] = Status?.ToString().ToLowerInvariant(),
            ["q"] = Query,
            ["tags"] = Tags is null ? null : string.Join(",", Tags),
            ["per_page"] = PerPage?.ToString(System.Globalization.CultureInfo.InvariantCulture)
        };
    }
}

public sealed class CreateDocumentRequest
{
    private string? _projectId;
    internal bool ProjectIdSpecified { get; private set; }
    public string? ProjectId { get => _projectId; init { _projectId = value; ProjectIdSpecified = true; } }
    public required string Title { get; init; }
    private string? _caption;
    internal bool CaptionSpecified { get; private set; }
    public string? Caption { get => _caption; init { _caption = value; CaptionSpecified = true; } }
    private string? _contentHtml;
    internal bool ContentHtmlSpecified { get; private set; }
    public string? ContentHtml { get => _contentHtml; init { _contentHtml = value; ContentHtmlSpecified = true; } }
    public DocumentStatus? Status { get; init; }
    public IReadOnlyList<string>? EditorIds { get; init; }
    public IReadOnlyList<string>? TagNames { get; init; }

    internal Dictionary<string, object?> ToPayload()
    {
        Validation.Required(Title, nameof(Title));
        Validation.MaxLength(Title, 500, nameof(Title));

        if (CaptionSpecified)
        {
            Validation.MaxLength(Caption, 2000, nameof(Caption));
        }

        if (ContentHtmlSpecified)
        {
            Validation.MaxLength(ContentHtml, 1000000, nameof(ContentHtml));
        }

        Validation.MaxItems(EditorIds, 100, nameof(EditorIds));
        Validation.MaxItems(TagNames, 20, nameof(TagNames));
        Validation.MaxEachLength(TagNames, 50, nameof(TagNames));

        var p = new Dictionary<string, object?> { ["title"] = Title };
        if (ProjectIdSpecified)
        {
            p["project_id"] = ProjectId;
        }

        if (CaptionSpecified)
        {
            p["caption"] = Caption;
        }

        if (ContentHtmlSpecified)
        {
            p["content_html"] = ContentHtml;
        }

        if (Status.HasValue)
        {
            p["status"] = Status.Value;
        }

        if (EditorIds is not null)
        {
            p["editor_ids"] = EditorIds;
        }

        if (TagNames is not null)
        {
            p["tag_names"] = TagNames;
        }

        return p;
    }
}

public sealed class UpdateDocumentRequest
{
    private string? _projectId;
    internal bool ProjectIdSpecified { get; private set; }
    public string? ProjectId { get => _projectId; init { _projectId = value; ProjectIdSpecified = true; } }
    public string? Title { get; init; }
    private string? _caption;
    internal bool CaptionSpecified { get; private set; }
    public string? Caption { get => _caption; init { _caption = value; CaptionSpecified = true; } }
    private string? _contentHtml;
    internal bool ContentHtmlSpecified { get; private set; }
    public string? ContentHtml { get => _contentHtml; init { _contentHtml = value; ContentHtmlSpecified = true; } }
    public DocumentStatus? Status { get; init; }
    public bool? Archived { get; init; }
    public IReadOnlyList<string>? EditorIds { get; init; }
    public IReadOnlyList<string>? TagNames { get; init; }

    internal Dictionary<string, object?> ToPayload()
    {
        Validation.MaxLength(Title, 500, nameof(Title));
        if (CaptionSpecified)
        {
            Validation.MaxLength(Caption, 2000, nameof(Caption));
        }

        if (ContentHtmlSpecified)
        {
            Validation.MaxLength(ContentHtml, 1000000, nameof(ContentHtml));
        }

        Validation.MaxItems(EditorIds, 100, nameof(EditorIds));
        Validation.MaxItems(TagNames, 20, nameof(TagNames));
        Validation.MaxEachLength(TagNames, 50, nameof(TagNames));

        var p = new Dictionary<string, object?>();
        if (ProjectIdSpecified)
        {
            p["project_id"] = ProjectId;
        }

        if (Title is not null)
        {
            p["title"] = Title;
        }

        if (CaptionSpecified)
        {
            p["caption"] = Caption;
        }

        if (ContentHtmlSpecified)
        {
            p["content_html"] = ContentHtml;
        }

        if (Status.HasValue)
        {
            p["status"] = Status.Value;
        }

        if (Archived.HasValue)
        {
            p["archived"] = Archived.Value;
        }

        if (EditorIds is not null)
        {
            p["editor_ids"] = EditorIds;
        }

        if (TagNames is not null)
        {
            p["tag_names"] = TagNames;
        }

        return p;
    }
}

public sealed class CreateDocumentCommentRequest
{
    public required string BodyHtml { get; init; }
    internal Dictionary<string, object?> ToPayload()
    {
        Validation.Required(BodyHtml, nameof(BodyHtml));
        Validation.MaxLength(BodyHtml, 200000, nameof(BodyHtml));

        return new() { ["body_html"] = BodyHtml };
    }
}

public sealed class SendNotificationRequest
{
    public required IReadOnlyList<string> UserIds { get; init; }
    public required string Title { get; init; }
    public required string Body { get; init; }
    private string? _url;
    internal bool UrlSpecified { get; private set; }
    public string? Url { get => _url; init { _url = value; UrlSpecified = true; } }

    internal Dictionary<string, object?> ToPayload()
    {
        Validation.Required(UserIds, nameof(UserIds));
        Validation.Required(Title, nameof(Title));
        Validation.Required(Body, nameof(Body));
        Validation.RangeCount(UserIds, 1, 100, nameof(UserIds));
        Validation.MaxLength(Title, 180, nameof(Title));
        Validation.MaxLength(Body, 2000, nameof(Body));

        if (UrlSpecified && Url is not null && Url != "/app" && !Url.StartsWith("/app/", StringComparison.Ordinal))
        {
            throw new Newfoundcodes.Okatana.Exceptions.OkatanaRequestValidationException("Url must be /app, an internal /app/... path, or null.");
        }

        var p = new Dictionary<string, object?> { ["user_ids"] = UserIds, ["title"] = Title, ["body"] = Body };
        if (UrlSpecified)
        {
            p["url"] = Url;
        }

        return p;
    }
}
