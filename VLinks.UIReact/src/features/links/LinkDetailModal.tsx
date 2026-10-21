import { useEffect, useRef, useState } from 'react'
import type { FormEvent } from 'react'
import { errorText } from '../../api/errors'
import { getLinkById, updateLink } from '../../api/linksApi'
import type { LinkDetail } from '../../api/types'
import { CopyLinkButton } from '../../components/CopyLinkButton'
import { Modal } from '../../components/Modal'
import type { Notify } from '../../components/Notice'
import { ClicksSection } from './ClicksSection'
import { formatDateTime, linkSourceLabel, parseTags } from './labels'
import { ShortLinksSection } from './ShortLinksSection'

interface LinkDetailModalProps {
  linkId: string
  onClose: () => void
  onChanged: () => void
  notify: Notify
}

// Карточка ссылки: заголовок/описание/теги, выделенный текст, короткие ссылки и переходы.
export function LinkDetailModal({ linkId, onClose, onChanged, notify }: LinkDetailModalProps) {
  const [link, setLink] = useState<LinkDetail | null>(null)
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [tagsText, setTagsText] = useState('')
  const [saving, setSaving] = useState(false)
  // onClose родителя меняется на каждой отрисовке — держим последнюю версию, чтобы не перезагружать карточку.
  const onCloseRef = useRef(onClose)
  onCloseRef.current = onClose

  useEffect(() => {
    let cancelled = false
    getLinkById(linkId)
      .then((detail) => {
        if (cancelled) {
          return
        }
        setLink(detail)
        setTitle(detail.title ?? '')
        setDescription(detail.description ?? '')
        setTagsText(detail.tags.join(', '))
      })
      .catch((error: unknown) => {
        if (!cancelled) {
          notify(errorText(error), { kind: 'error' })
          onCloseRef.current()
        }
      })
    return () => {
      cancelled = true
    }
  }, [linkId, notify])

  // После действий с короткими ссылками: перечитать карточку, не трогая поля формы.
  const refresh = async () => {
    try {
      setLink(await getLinkById(linkId))
    } catch (error) {
      notify(errorText(error), { kind: 'error' })
    }
  }

  const handleSave = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    try {
      await updateLink(linkId, {
        title: title.trim() || null,
        description: description.trim() || null,
        tags: parseTags(tagsText),
      })
      notify('Изменения сохранены')
      onChanged()
      await refresh()
    } catch (error) {
      notify(errorText(error), { kind: 'error' })
    } finally {
      setSaving(false)
    }
  }

  return (
    <Modal title={link?.title || 'Ссылка'} onClose={onClose} className="modal-panel--xl">
      {!link ? (
        <p className="muted">Загрузка…</p>
      ) : (
        <>
          <div className="link-detail-url">
            <a href={link.url} target="_blank" rel="noopener noreferrer">
              {link.url}
            </a>
            <CopyLinkButton text={link.url} />
          </div>
          <div className="link-detail-meta">
            Сохранена {formatDateTime(link.createdAt)}, {linkSourceLabel[link.source]} · переходов: {link.clickCount}
            {link.lastClickedAt && `, последний ${formatDateTime(link.lastClickedAt)}`}
          </div>

          <form className="link-form" onSubmit={handleSave}>
            <label>
              Заголовок
              <input value={title} maxLength={500} onChange={(event) => setTitle(event.target.value)} />
            </label>
            <label>
              Описание
              <textarea value={description} maxLength={4000} onChange={(event) => setDescription(event.target.value)} />
            </label>
            <label>
              Теги
              <input
                value={tagsText}
                placeholder="через запятую или пробел"
                onChange={(event) => setTagsText(event.target.value)}
              />
            </label>
            <div className="form-actions">
              <button type="submit" className="primary-button" disabled={saving}>
                {saving ? 'Сохраняю…' : 'Сохранить'}
              </button>
            </div>
          </form>

          {link.selectedText && <blockquote className="selected-text">{link.selectedText}</blockquote>}

          <ShortLinksSection link={link} onChanged={() => void refresh()} notify={notify} />
          <ClicksSection linkId={link.id} notify={notify} />
        </>
      )}
    </Modal>
  )
}
