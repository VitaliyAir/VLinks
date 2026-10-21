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

// "Работа / .NET" — путь папки для списка выбора.
export function folderPath(folders: Folder[], id: string): string {
  const byId = new Map(folders.map((folder) => [folder.id, folder]))
  const parts: string[] = []
  let current = byId.get(id)
  while (current) {
    parts.unshift(current.name)
    current = current.parentId ? byId.get(current.parentId) : undefined
  }
  return parts.join(' / ')
}
