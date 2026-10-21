import type { Folder } from '../../api/types'

export interface FolderNode {
  folder: Folder
  children: FolderNode[]
}

// Дерево из плоского списка API; внутри уровня — по OrderIndex, затем по имени.
export function buildFolderTree(folders: Folder[]): FolderNode[] {
  const nodes = new Map(folders.map((folder) => [folder.id, { folder, children: [] as FolderNode[] }]))
  const roots: FolderNode[] = []

  for (const folder of folders) {
    const node = nodes.get(folder.id)!
    const parent = folder.parentId ? nodes.get(folder.parentId) : undefined
    ;(parent ? parent.children : roots).push(node)
  }

  const sort = (list: FolderNode[]) => {
    list.sort((a, b) => a.folder.orderIndex - b.folder.orderIndex || a.folder.name.localeCompare(b.folder.name, 'ru'))
    list.forEach((node) => sort(node.children))
  }
  sort(roots)

  return roots
}

// Папка и все вложенные — их нельзя выбрать новым родителем при переносе этой папки.
export function collectSubtreeIds(folders: Folder[], rootId: string): Set<string> {
  const ids = new Set([rootId])
  let added = true
  while (added) {
    added = false
    for (const folder of folders) {
      if (folder.parentId && ids.has(folder.parentId) && !ids.has(folder.id)) {
        ids.add(folder.id)
        added = true
      }
    }
  }
  return ids
}

// Папки от корня до указанной включительно — для хлебных крошек.
export function folderTrail(folders: Folder[], id: string): Folder[] {
  const byId = new Map(folders.map((folder) => [folder.id, folder]))
  const trail: Folder[] = []
  let current = byId.get(id)
  while (current) {
    trail.unshift(current)
    current = current.parentId ? byId.get(current.parentId) : undefined
  }
  return trail
}

// "Работа / .NET" — путь папки для списка выбора.
export function folderPath(folders: Folder[], id: string): string {
  return folderTrail(folders, id)
    .map((folder) => folder.name)
    .join(' / ')
}

export type FolderMatch =
  | { kind: 'none' }
  | { kind: 'found'; folder: Folder }
  | { kind: 'notFound' }
  | { kind: 'ambiguous' }

const normalizePath = (value: string) => value.trim().replace(/\s*\/\s*/g, ' / ').toLowerCase()

// Папка по тексту из строки сохранения, без учёта регистра: сначала полный путь ("Работа / .NET"),
// потом просто имя — если папка с таким именем одна.
export function resolveFolder(folders: Folder[], text: string): FolderMatch {
  const needle = normalizePath(text)
  if (needle === '') {
    return { kind: 'none' }
  }

  const byPath = folders.find((folder) => normalizePath(folderPath(folders, folder.id)) === needle)
  if (byPath) {
    return { kind: 'found', folder: byPath }
  }

  const byName = folders.filter((folder) => folder.name.toLowerCase() === needle)
  if (byName.length === 1) {
    return { kind: 'found', folder: byName[0] }
  }
  return byName.length > 1 ? { kind: 'ambiguous' } : { kind: 'notFound' }
}
