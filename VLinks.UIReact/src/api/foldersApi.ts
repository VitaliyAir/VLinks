import { apiDelete, apiGet, apiPatch, apiPost, apiPut } from './httpClient'
import type { CreateFolderRequest, Folder, UpdateFolderRequest } from './types'

// GET /api/vfolders — все папки плоским списком (дерево строит folderTree.ts).
export function getFolders(): Promise<Folder[]> {
  return apiGet<Folder[]>('/vfolders')
}

export function createFolder(input: CreateFolderRequest): Promise<{ id: string }> {
  return apiPost<{ id: string }>('/vfolders', input)
}

export function updateFolder(id: string, input: UpdateFolderRequest): Promise<void> {
  return apiPut(`/vfolders/${id}`, input)
}

// PATCH /api/vfolders/{id}/move — к другому родителю (null — в корень).
export function moveFolder(id: string, newParentId: string | null): Promise<void> {
  return apiPatch(`/vfolders/${id}/move`, { newParentId })
}

// DELETE /api/vfolders/{id} — 409, если в папке или ниже есть ссылки.
export function deleteFolder(id: string): Promise<void> {
  return apiDelete(`/vfolders/${id}`)
}
