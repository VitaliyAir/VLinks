import { apiBeacon, apiDelete, apiGet, apiPatch, apiPost, apiPut } from './httpClient'
import { ClickSource } from './types'
import type {
  Click,
  LinkDetail,
  LinkListItem,
  LinksFilter,
  PagedResult,
  SaveLinkRequest,
  SaveLinkResponse,
  TagCount,
  UpdateLinkRequest,
} from './types'

// GET /api/vlinks — ссылки с фильтрами, новые сверху.
export function getLinks(filter: LinksFilter, page = 1, pageSize = 30): Promise<PagedResult<LinkListItem>> {
  const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) })
  if (filter.withoutFolder) {
    params.set('withoutFolder', 'true')
  } else if (filter.folderId) {
    params.set('folderId', filter.folderId)
  }
  if (filter.isFavorite !== null) {
    params.set('isFavorite', String(filter.isFavorite))
  }
  if (filter.tag) {
    params.set('tag', filter.tag)
  }
  if (filter.domain) {
    params.set('domain', filter.domain)
  }
  if (filter.search) {
    params.set('search', filter.search)
  }
  params.set('isArchived', String(filter.isArchived))
  return apiGet<PagedResult<LinkListItem>>(`/vlinks?${params.toString()}`)
}

// GET /api/vlinks/{id} — карточка ссылки с короткими ссылками и числом переходов.
export function getLinkById(id: string): Promise<LinkDetail> {
  return apiGet<LinkDetail>(`/vlinks/${id}`)
}

// POST /api/vlinks — сохранить; если адрес уже есть, вернётся существующая ссылка (isNew = false).
export function saveLink(input: SaveLinkRequest): Promise<SaveLinkResponse> {
  return apiPost<SaveLinkResponse>('/vlinks', input)
}

// PUT /api/vlinks/{id} — заголовок, описание, теги.
export function updateLink(id: string, input: UpdateLinkRequest): Promise<void> {
  return apiPut(`/vlinks/${id}`, input)
}

export function setLinkFavorite(id: string, value: boolean): Promise<void> {
  return apiPatch(`/vlinks/${id}/favorite`, { value })
}

export function setLinkArchived(id: string, value: boolean): Promise<void> {
  return apiPatch(`/vlinks/${id}/archive`, { value })
}

// PATCH /api/vlinks/{id}/move — в папку (null — без папки).
export function moveLink(id: string, folderId: string | null): Promise<void> {
  return apiPatch(`/vlinks/${id}/move`, { folderId })
}

// DELETE /api/vlinks/{id} — мягкое удаление вместе с короткими ссылками.
export function deleteLink(id: string): Promise<void> {
  return apiDelete(`/vlinks/${id}`)
}

// POST /api/vlinks/{id}/refresh-metadata — сервер заново скачает заголовок, описание и иконку.
export function refreshMetadata(id: string): Promise<void> {
  return apiPost<void>(`/vlinks/${id}/refresh-metadata`, {})
}

// GET /api/vlinks/tags — теги с числом ссылок.
export function getTags(): Promise<TagCount[]> {
  return apiGet<TagCount[]>('/vlinks/tags')
}

// GET /api/vlinks/{id}/clicks — переходы, новые сверху.
export function getLinkClicks(id: string, includeBots: boolean, page = 1, pageSize = 20): Promise<PagedResult<Click>> {
  const params = new URLSearchParams({ includeBots: String(includeBots), page: String(page), pageSize: String(pageSize) })
  return apiGet<PagedResult<Click>>(`/vlinks/${id}/clicks?${params.toString()}`)
}

// POST /api/vlinks/{id}/clicks — пользователь открыл ссылку из приложения (не ждём ответа).
export function recordOpen(id: string): void {
  apiBeacon(`/vlinks/${id}/clicks`, { source: ClickSource.App })
}
