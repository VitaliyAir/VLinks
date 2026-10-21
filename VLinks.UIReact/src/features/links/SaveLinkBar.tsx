import { useEffect, useRef, useState } from 'react'
import type { FormEvent } from 'react'
import { errorText } from '../../api/errors'
import { saveLink } from '../../api/linksApi'
import { LinkSource } from '../../api/types'
import type { Notify } from '../../components/Notice'
import { isHttpUrl, withScheme } from './urls'
import './links.css'

interface SaveLinkBarProps {
  folderId: string | null
  onSaved: () => void
  notify: Notify
}

// Строка "вставьте ссылку": Enter — сохранить (в выбранную папку), галочка — сразу короткая ссылка.
export function SaveLinkBar({ folderId, onSaved, notify }: SaveLinkBarProps) {
  const [url, setUrl] = useState('')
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

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    const value = withScheme(url)
    if (!isHttpUrl(value)) {
      notify('Введите адрес http:// или https://', { kind: 'error' })
      return
    }

    setSaving(true)
    try {
      const result = await saveLink({ url: value, folderId, source: LinkSource.Manual, createShortLink })
      setUrl('')
      const text = result.isNew ? 'Ссылка сохранена' : 'Эта ссылка уже была сохранена'
      notify(result.shortUrl ? `${text}. Короткая: ${result.shortUrl}` : text, { copy: result.shortUrl ?? undefined })
      onSaved()
    } catch (error) {
      notify(errorText(error), { kind: 'error' })
    } finally {
      setSaving(false)
    }
  }

  return (
    <form className="save-bar" onSubmit={handleSubmit}>
      <input
        ref={inputRef}
        type="text"
        value={url}
        placeholder="Вставьте ссылку…"
        aria-label="Адрес ссылки"
        disabled={saving}
        onChange={(event) => setUrl(event.target.value)}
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
