import { useEffect, useRef, useState } from 'react'
import type { FormEvent } from 'react'
import { Eraser } from 'lucide-react'
import { errorText } from '../../api/errors'
import { saveLink } from '../../api/linksApi'
import { LinkSource } from '../../api/types'
import type { Folder } from '../../api/types'
import type { Notify } from '../../components/Notice'
import { folderPath, resolveFolder } from '../folders/folderTree'
import { parseTags } from './labels'
import { isHttpUrl, withScheme } from './urls'
import './links.css'

// Как TagNormalizer.MaxTags на сервере.
const MAX_TAGS = 20

interface SaveLinkBarProps {
  folders: Folder[]
  folderId: string | null
  onSaved: () => void
  notify: Notify
}

// Строка "вставьте ссылку": название и папка необязательны (папку можно выбрать из списка или ввести имя),
// Enter — сохранить, галочка — сразу короткая ссылка.
export function SaveLinkBar({ folders, folderId, onSaved, notify }: SaveLinkBarProps) {
  const [url, setUrl] = useState('')
  const [title, setTitle] = useState('')
  const [folderText, setFolderText] = useState('')
  const [tagsText, setTagsText] = useState('')
  const [createShortLink, setCreateShortLink] = useState(false)
  const [saving, setSaving] = useState(false)
  const inputRef = useRef<HTMLInputElement>(null)

  // Ссылка, вставленная вне полей ввода, подставляется в строку сохранения.
  useEffect(() => {
    const handlePaste = (event: ClipboardEvent) => {
      const target = event.target as HTMLElement | null
      if (target?.closest('input, textarea, [contenteditable="true"]')) {
        return
      }
      const text = event.clipboardData?.getData('text/plain').trim() ?? ''
      if (!isHttpUrl(text)) {
        return
      }
      event.preventDefault()
      setUrl(text)
      inputRef.current?.focus()
    }

    document.addEventListener('paste', handlePaste)
    return () => document.removeEventListener('paste', handlePaste)
  }, [])

  // Папка по умолчанию — выбранная слева; к ней поле возвращается и после сохранения.
  const defaultFolderText = () => (folderId ? folderPath(folders, folderId) : '')

  useEffect(() => {
    setFolderText(defaultFolderText())
  }, [folderId])

  // Сбросить всё введённое (если начали добавлять не ту ссылку); папка — к значению по умолчанию.
  const isPristine =
    url === '' && title === '' && tagsText === '' && !createShortLink && folderText === defaultFolderText()

  const handleClear = () => {
    setUrl('')
    setTitle('')
    setTagsText('')
    setCreateShortLink(false)
    setFolderText(defaultFolderText())
    inputRef.current?.focus()
  } // folders не в зависимостях: перечитывание списка не должно стирать введённое имя

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    const value = withScheme(url)
    if (!isHttpUrl(value)) {
      notify('Введите адрес http:// или https://', { kind: 'error' })
      return
    }

    const tags = parseTags(tagsText)
    if (tags.length > MAX_TAGS) {
      notify(`Не больше ${MAX_TAGS} тегов`, { kind: 'error' })
      return
    }

    setSaving(true)
    try {
      const match = resolveFolder(folders, folderText)
      const result = await saveLink({
        url: value,
        title: title.trim() || null,
        tags: tags.length > 0 ? tags : null,
        folderId: match.kind === 'found' ? match.folder.id : null,
        source: LinkSource.Manual,
        createShortLink,
      })
      setUrl('')
      setTitle('')
      setTagsText('')
      setFolderText(defaultFolderText())
      const text = result.isNew ? 'Ссылка сохранена' : 'Эта ссылка уже была сохранена'
      notify(result.shortUrl ? `${text}. Короткая: ${result.shortUrl}` : text, { copy: result.shortUrl ?? undefined })
      if (match.kind === 'notFound' || match.kind === 'ambiguous') {
        const reason = match.kind === 'notFound' ? 'не найдена' : 'есть в нескольких местах — укажите путь'
        notify(
          result.isNew
            ? `Папка «${folderText.trim()}» ${reason}: ссылка сохранена без папки`
            : `Папка «${folderText.trim()}» ${reason}: папка ссылки не изменена`,
          { kind: 'error' },
        )
      }
      onSaved()
    } catch (error) {
      notify(errorText(error), { kind: 'error' })
    } finally {
      setSaving(false)
    }
  }

  return (
    <form className="save-bar" onSubmit={handleSubmit}>
      <button
        type="button"
        className="icon-button save-bar-clear"
        title="Очистить поля"
        aria-label="Очистить поля"
        disabled={saving || isPristine}
        onClick={handleClear}
      >
        <Eraser size={18} />
      </button>
      <input
        ref={inputRef}
        type="text"
        className="save-bar-url"
        value={url}
        placeholder="Вставьте ссылку…"
        aria-label="Адрес ссылки"
        disabled={saving}
        onChange={(event) => setUrl(event.target.value)}
      />
      <input
        type="text"
        className="save-bar-title"
        value={title}
        maxLength={500}
        placeholder="Название (необязательно)"
        aria-label="Название ссылки"
        disabled={saving}
        onChange={(event) => setTitle(event.target.value)}
      />
      <input
        type="text"
        className="save-bar-folder"
        value={folderText}
        list="save-bar-folders"
        placeholder="Папка (необязательно)"
        aria-label="Папка"
        disabled={saving}
        onChange={(event) => setFolderText(event.target.value)}
      />
      <datalist id="save-bar-folders">
        {folders
          .map((folder) => folderPath(folders, folder.id))
          .sort((a, b) => a.localeCompare(b, 'ru'))
          .map((path) => (
            <option key={path} value={path} />
          ))}
      </datalist>
      <input
        type="text"
        className="save-bar-tags"
        value={tagsText}
        placeholder="Теги (необязательно)"
        title="Через запятую или пробел"
        aria-label="Теги"
        disabled={saving}
        onChange={(event) => setTagsText(event.target.value)}
      />
      <label className="save-bar-short" title="Сразу создать короткую ссылку">
        <input
          type="checkbox"
          checked={createShortLink}
          onChange={(event) => setCreateShortLink(event.target.checked)}
        />
        короткая
      </label>
      <button type="submit" className="primary-button" disabled={saving || url.trim() === ''}>
        {saving ? 'Сохраняю…' : 'Сохранить'}
      </button>
    </form>
  )
}
