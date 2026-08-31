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
using Newfoundcodes.Okatana.Requests;

namespace Okatana.Examples;

internal static class DocumentPublishingPipeline
{
    internal static async Task RunAsync()
    {
        using var client = ExampleEnvironment.CreateClient();
        var document = await client.Organizations.CreateDocumentAsync(ExampleEnvironment.OrganizationId, new CreateDocumentRequest
        {
            ProjectId = ExampleEnvironment.ProjectId,
            Title = "Production deployment runbook",
            Caption = "Generated from the operations repository.",
            ContentHtml = "<h1>Deployment</h1><p>Validate health checks before shifting traffic.</p>",
            Status = DocumentStatus.Draft,
            TagNames = ["operations", "production", "runbook"]
        });

        await client.Documents.CreateCommentAsync(document.Id, new CreateDocumentCommentRequest
        {
            BodyHtml = "<p>Automated validation passed. Publishing the reviewed revision.</p>"
        });

        document = await client.Documents.UpdateAsync(document.Id, new UpdateDocumentRequest { Status = DocumentStatus.Published });
        Console.WriteLine($"Published document {document.Id}: {document.Title}");
    }
}
