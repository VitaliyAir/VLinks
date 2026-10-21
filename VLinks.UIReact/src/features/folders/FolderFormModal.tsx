import { useState } from 'react'
import type { FormEvent } from 'react'
import { FOLDER_ICONS, FolderIcon } from '../../components/FolderIcon'
import { Modal } from '../../components/Modal'

interface FolderFormModalProps {
  title: string
  initialName?: string
  initialIcon?: string | null
  onSubmit: (name: string, icon: string | null) => Promise<boolean>
  onClose: () => void
}

// Название и иконка папки; повторный клик по выбранной иконке — без иконки.
export function FolderFormModal({ title, initialName = '', initialIcon = null, onSubmit, onClose }: FolderFormModalProps) {
  const [name, setName] = useState(initialName)
  const [icon, setIcon] = useState<string | null>(initialIcon)
  const [saving, setSaving] = useState(false)

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    if (name.trim() === '') {
      return
    }
    setSaving(true)
    const ok = await onSubmit(name.trim(), icon)
    setSaving(false)
    if (ok) {
      onClose()
    }
  }

  return (
    <Modal title={title} onClose={onClose}>
      <form className="folder-form" onSubmit={handleSubmit}>
        <label>
          Название
          <input autoFocus value={name} maxLength={100} onChange={(event) => setName(event.target.value)} />
        </label>
        <fieldset className="icon-picker">
          <legend>Иконка</legend>
          {Object.keys(FOLDER_ICONS).map((key) => (
            <button
              key={key}
              type="button"
              className={`icon-option${icon === key ? ' selected' : ''}`}
              title={key}
              aria-label={key}
              aria-pressed={icon === key}
              onClick={() => setIcon(icon === key ? null : key)}
            >
              <FolderIcon icon={key} size={18} />
            </button>
          ))}
        </fieldset>
        <div className="form-actions">
          <button type="button" className="secondary-button" onClick={onClose}>
            Отмена
          </button>
          <button type="submit" className="primary-button" disabled={saving || name.trim() === ''}>
            Сохранить
          </button>
        </div>
      </form>
    </Modal>
  )
}
