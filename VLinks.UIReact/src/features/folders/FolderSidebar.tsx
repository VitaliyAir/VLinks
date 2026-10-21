import { useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { ChevronDown, ChevronRight, Inbox, List, Plus, Star } from 'lucide-react'
import { errorText } from '../../api/errors'
import { createFolder, deleteFolder, moveFolder, updateFolder } from '../../api/foldersApi'
import type { Folder } from '../../api/types'
import { ActionMenu } from '../../components/ActionMenu'
import { FolderIcon } from '../../components/FolderIcon'
import type { Notify } from '../../components/Notice'
import type { Section } from '../section'
import { FolderFormModal } from './FolderFormModal'
import { FolderPickerModal } from './FolderPickerModal'
import { buildFolderTree, collectSubtreeIds } from './folderTree'
import type { FolderNode } from './folderTree'
import './folders.css'

interface FolderSidebarProps {
  folders: Folder[]
  section: Section
  onSelect: (section: Section) => void
  onFoldersChanged: () => Promise<void>
  notify: Notify
}

type FolderDialog =
  | { mode: 'create'; parentId: string | null }
  | { mode: 'edit'; folder: Folder }
  | { mode: 'move'; folder: Folder }

export function FolderSidebar({ folders, section, onSelect, onFoldersChanged, notify }: FolderSidebarProps) {
  const [collapsed, setCollapsed] = useState<Set<string>>(() => new Set())
  const [dialog, setDialog] = useState<FolderDialog | null>(null)
  const tree = useMemo(() => buildFolderTree(folders), [folders])

  // Ошибки API (409 "не пуста", "имя занято") — сообщением; true — действие прошло.
  const run = async (action: () => Promise<unknown>, success: string): Promise<boolean> => {
    try {
      await action()
      notify(success)
      await onFoldersChanged()
      return true
    } catch (error) {
      notify(errorText(error), { kind: 'error' })
      return false
    }
  }

  const toggle = (id: string) =>
    setCollapsed((current) => {
      const next = new Set(current)
      if (next.has(id)) {
        next.delete(id)
      } else {
        next.add(id)
      }
      return next
    })

  const expand = (id: string | null) => {
    if (!id) {
      return
    }
    setCollapsed((current) => {
      if (!current.has(id)) {
        return current
      }
      const next = new Set(current)
      next.delete(id)
      return next
    })
  }

  const handleDelete = (folder: Folder) => {
    if (!window.confirm(`Удалить папку «${folder.name}»? Пустые вложенные папки удалятся вместе с ней.`)) {
      return
    }
    void run(() => deleteFolder(folder.id), 'Папка удалена')
  }

  const sectionButton = (target: Section, icon: ReactNode, label: string) => (
    <button
      type="button"
      className={`sidebar-item${section.kind === target.kind ? ' active' : ''}`}
      onClick={() => onSelect(target)}
    >
      {icon}
      <span>{label}</span>
    </button>
  )

  const renderNode = (node: FolderNode, depth: number): ReactNode => {
    const { folder, children } = node
    const isCollapsed = collapsed.has(folder.id)
    const isActive = section.kind === 'folder' && section.folderId === folder.id

    return (
      <li key={folder.id}>
        <div className={`folder-row${isActive ? ' active' : ''}`} style={{ paddingLeft: `${depth * 14}px` }}>
          {children.length > 0 ? (
            <button
              type="button"
              className="icon-button folder-toggle"
              aria-label={isCollapsed ? 'Развернуть' : 'Свернуть'}
              onClick={() => toggle(folder.id)}
            >
              {isCollapsed ? <ChevronRight size={14} /> : <ChevronDown size={14} />}
            </button>
          ) : (
            <span className="folder-toggle" />
          )}
          <button type="button" className="folder-name" onClick={() => onSelect({ kind: 'folder', folderId: folder.id })}>
            <FolderIcon icon={folder.icon} />
            <span className="folder-label">{folder.name}</span>
            {folder.linkCount > 0 && <span className="folder-count">{folder.linkCount}</span>}
          </button>
          <ActionMenu
            label={`Действия с папкой ${folder.name}`}
            items={[
              { label: 'Новая подпапка', onClick: () => setDialog({ mode: 'create', parentId: folder.id }) },
              { label: 'Изменить…', onClick: () => setDialog({ mode: 'edit', folder }) },
              { label: 'Переместить…', onClick: () => setDialog({ mode: 'move', folder }) },
              { label: 'Удалить', onClick: () => handleDelete(folder), danger: true },
            ]}
          />
        </div>
        {!isCollapsed && children.length > 0 && <ul>{children.map((child) => renderNode(child, depth + 1))}</ul>}
      </li>
    )
  }

  return (
    <aside className="sidebar">
      <nav className="sidebar-sections">
        {sectionButton({ kind: 'favorites' }, <Star size={16} />, 'Избранное')}
        {sectionButton({ kind: 'all' }, <List size={16} />, 'Все ссылки')}
        {sectionButton({ kind: 'noFolder' }, <Inbox size={16} />, 'Без папки')}
      </nav>

      <div className="sidebar-folders-header">
        <span>Папки</span>
        <button
          type="button"
          className="icon-button"
          title="Новая папка"
          aria-label="Новая папка"
          onClick={() => setDialog({ mode: 'create', parentId: null })}
        >
          <Plus size={16} />
        </button>
      </div>

      {tree.length === 0 ? (
        <p className="sidebar-empty">Папок пока нет</p>
      ) : (
        <ul className="folder-tree">{tree.map((node) => renderNode(node, 0))}</ul>
      )}

      {dialog?.mode === 'create' && (
        <FolderFormModal
          title={dialog.parentId ? 'Новая подпапка' : 'Новая папка'}
          onClose={() => setDialog(null)}
          onSubmit={async (name, icon) => {
            const ok = await run(() => createFolder({ name, icon, parentId: dialog.parentId }), 'Папка создана')
            if (ok) {
              expand(dialog.parentId)
            }
            return ok
          }}
        />
      )}

      {dialog?.mode === 'edit' && (
        <FolderFormModal
          title="Изменить папку"
          initialName={dialog.folder.name}
          initialIcon={dialog.folder.icon}
          onClose={() => setDialog(null)}
          onSubmit={(name, icon) => run(() => updateFolder(dialog.folder.id, { name, icon }), 'Папка изменена')}
        />
      )}

      {dialog?.mode === 'move' && (
        <FolderPickerModal
          title={`Переместить «${dialog.folder.name}»`}
          folders={folders}
          excludeIds={collectSubtreeIds(folders, dialog.folder.id)}
          currentId={dialog.folder.parentId}
          rootLabel="В корень"
          onPick={(parentId) => {
            const folder = dialog.folder
            setDialog(null)
            void run(() => moveFolder(folder.id, parentId), 'Папка перемещена').then((ok) => {
              if (ok) {
                expand(parentId)
              }
            })
          }}
          onClose={() => setDialog(null)}
        />
      )}
    </aside>
  )
}
