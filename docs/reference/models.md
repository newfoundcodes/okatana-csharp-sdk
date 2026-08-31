# Response model reference

Response records use `System.Text.Json` attributes for the API wire names. Most model types inherit `OkatanaModel`, which stores unknown JSON fields in `Extra`. This supports compatible response growth without discarding new data.

## `Project`

| JSON field | Schema |
| --- | --- |
| `id` | string |
| `organization_id` | string |
| `name` | string |
| `key` | string |
| `description` | string | null |
| `archived_at` | string | null (date-time) |

## `Board`

| JSON field | Schema |
| --- | --- |
| `id` | string |
| `project_id` | string |
| `name` | string |
| `slug` | string |
| `position` | integer |
| `color` | string | null |
| `wip_limit` | integer | null |
| `is_done` | boolean |
| `is_hidden` | boolean |

## `Ticket`

| JSON field | Schema |
| --- | --- |
| `id` | string |
| `project_id` | string |
| `board_id` | string |
| `number` | integer |
| `title` | string |
| `description_html` | string | null |
| `priority` | string enum: lowest, low, normal, high, highest, critical |
| `position` | integer |
| `due_at` | string | null (date-time) |
| `started_at` | string | null (date-time) |
| `completed_at` | string | null (date-time) |
| `api_credential_id` | string | null |
| `archived_at` | string | null (date-time) |

## `Document`

| JSON field | Schema |
| --- | --- |
| `id` | string |
| `organization_id` | string |
| `project_id` | string | null |
| `author_id` | string | null |
| `title` | string |
| `caption` | string | null |
| `content_html` | string | null |
| `status` | string enum: draft, published |
| `api_credential_id` | string | null |
| `published_at` | string | null (date-time) |
| `archived_at` | string | null (date-time) |
| `tags` | array<object> |
| `created_at` | string (date-time) |
| `updated_at` | string (date-time) |

## Flexible models

The OpenAPI file does not define component schemas for every response body. The SDK therefore provides flexible typed records for `Organization`, `ProjectMember`, `ProjectLabel`, `ProjectTag`, ticket/document comments, project analytics, and notification batch results. Known fields are typed; additional JSON fields remain available in `Extra`.
