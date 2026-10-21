import { apiDelete, apiPatch, apiPost } from './httpClient'
import type { ShortLink } from './types'

// POST /api/vshortlinks — новая короткая ссылка (код генерирует сервер).
export function createShortLink(linkId: string, expiresAt: string | null): Promise<ShortLink> {
  return apiPost<ShortLink>('/vshortlinks', { linkId, expiresAt })
}

export function setShortLinkActive(id: string, value: boolean): Promise<void> {
  return apiPatch(`/vshortlinks/${id}/active`, { value })
}

// null — бессрочно.
export function setShortLinkExpiry(id: string, expiresAt: string | null): Promise<void> {
  return apiPatch(`/vshortlinks/${id}/expiry`, { expiresAt })
}

// Мягкое удаление; код больше никогда не выдаётся.
export function deleteShortLink(id: string): Promise<void> {
  return apiDelete(`/vshortlinks/${id}`)
}
