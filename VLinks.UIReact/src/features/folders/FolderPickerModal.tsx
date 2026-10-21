import { useMemo, useState } from 'react'
import { Inbox } from 'lucide-react'
import type { Folder } from '../../api/types'
import { FolderIcon } from '../../components/FolderIcon'
import { Modal } from '../../components/Modal'
import { folderPath } from './folderTree'

interface FolderPickerModalProps {
  title: string
  folders: Folder[]
  excludeIds?: Set<string>
  currentId: string | null
  rootLabel: string
  onPick: (folderId: string | null) => void
  onClose: () => void
}

// Выбор папки для переноса (ссылки или папки): поиск по пути, текущее место недоступно.
export function FolderPickerModal({ title, folders, excludeIds, currentId, rootLabel, onPick, onClose }: FolderPickerModalProps) {
  const [query, setQuery] = useState('')

  const options = useMemo(() => {
    const needle = query.trim().toLowerCase()
    return folders
      .filter((folder) => !excludeIds?.has(folder.id))
      .map((folder) => ({ id: folder.id, icon: folder.icon, path: folderPath(folders, folder.id) }))
      .filter((option) => option.path.toLowerCase().includes(needle))
      .sort((a, b) => a.path.localeCompare(b.path, 'ru'))
  }, [folders, excludeIds, query])

  return (
    <Modal title={title} onClose={onClose}>
      <input
        autoFocus
        className="picker-search"
        value={query}
        placeholder="Поиск папки…"
        aria-label="Поиск папки"
        onChange={(event) => setQuery(event.target.value)}
      />
      <ul className="picker-list">
        <li>
          <button type="button" disabled={currentId === null} onClick={() => onPick(null)}>
            <Inbox size={16} aria-hidden="true" />
            {rootLabel}
          </button>
        </li>
        {options.map((option) => (
          <li key={option.id}>
            <button type="button" disabled={option.id === currentId} onClick={() => onPick(option.id)}>
              <FolderIcon icon={option.icon} />
              {option.path}
            </button>
          </li>
        ))}
      </ul>
    </Modal>
  )
}
