import { useState } from 'react'
import { Trash2 } from 'lucide-react'
import { errorText } from '../../api/errors'
import { createShortLink, deleteShortLink, setShortLinkActive, setShortLinkExpiry } from '../../api/shortLinksApi'
import type { LinkDetail, ShortLink } from '../../api/types'
import { CopyLinkButton } from '../../components/CopyLinkButton'
import type { Notify } from '../../components/Notice'
import { formatDateTime, toLocalInput } from './labels'

interface ShortLinksSectionProps {
  link: LinkDetail
  onChanged: () => void
  notify: Notify
}

export function ShortLinksSection({ link, onChanged, notify }: ShortLinksSectionProps) {
  const [newExpiresAt, setNewExpiresAt] = useState('')
  const [busy, setBusy] = useState(false)

  const run = async (action: () => Promise<unknown>, success?: string) => {
    setBusy(true)
    try {
      await action()
      if (success) {
        notify(success)
      }
      onChanged()
    } catch (error) {
      notify(errorText(error), { kind: 'error' })
    } finally {
      setBusy(false)
    }
  }

  const handleCreate = () =>
    run(async () => {
      const created = await createShortLink(link.id, newExpiresAt ? new Date(newExpiresAt).toISOString() : null)
      setNewExpiresAt('')
      notify(`Короткая ссылка: ${created.shortUrl}`, { copy: created.shortUrl })
    })

  // Срок сохраняется, когда поле теряет фокус и значение изменилось; пусто — бессрочно.
  const handleExpiryBlur = (shortLink: ShortLink, value: string) => {
    if (value === toLocalInput(shortLink.expiresAt)) {
      return
    }
    void run(
      () => setShortLinkExpiry(shortLink.id, value ? new Date(value).toISOString() : null),
      value ? 'Срок действия изменён' : 'Срок действия снят',
    )
  }

  const handleDelete = (shortLink: ShortLink) => {
    if (!window.confirm(`Удалить короткую ссылку ${shortLink.code}? Этот код больше не будет выдан.`)) {
      return
    }
    void run(() => deleteShortLink(shortLink.id), 'Короткая ссылка удалена')
  }

  const now = Date.now()

  return (
    <div className="detail-section">
      <h3>Короткие ссылки</h3>
      {link.shortLinks.length === 0 ? (
        <p className="muted">Коротких ссылок нет.</p>
      ) : (
        <table className="data-table">
          <thead>
            <tr>
              <th>Адрес</th>
              <th>Переходы</th>
              <th>Последний</th>
              <th>Активна</th>
              <th>Действует до</th>
              <th aria-label="Удалить" />
            </tr>
          </thead>
          <tbody>
            {link.shortLinks.map((shortLink) => {
              const expired = shortLink.expiresAt !== null && new Date(shortLink.expiresAt).getTime() <= now
              return (
                <tr key={`${shortLink.id}-${shortLink.expiresAt ?? ''}`}>
                  <td className="wrap">
                    <a className="short-code" href={shortLink.shortUrl} target="_blank" rel="noopener noreferrer">
                      {shortLink.shortUrl}
                    </a>
                    <CopyLinkButton text={shortLink.shortUrl} />
                    {expired && <span className="short-expired">истекла</span>}
                  </td>
                  <td>{shortLink.clickCount}</td>
                  <td>{shortLink.lastClickedAt ? formatDateTime(shortLink.lastClickedAt) : '—'}</td>
                  <td>
                    <input
                      type="checkbox"
                      checked={shortLink.isActive}
                      disabled={busy}
                      aria-label="Активна"
                      onChange={(event) => void run(() => setShortLinkActive(shortLink.id, event.target.checked))}
                    />
                  </td>
                  <td>
                    <input
                      type="datetime-local"
                      defaultValue={toLocalInput(shortLink.expiresAt)}
                      disabled={busy}
                      aria-label="Действует до"
                      onBlur={(event) => handleExpiryBlur(shortLink, event.target.value)}
                    />
                  </td>
                  <td>
                    <button
                      type="button"
                      className="icon-button"
                      title="Удалить"
                      aria-label="Удалить"
                      disabled={busy}
                      onClick={() => handleDelete(shortLink)}
                    >
                      <Trash2 size={14} />
                    </button>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      )}

      <div className="short-create">
        <label>
          Действует до (необязательно){' '}
          <input type="datetime-local" value={newExpiresAt} onChange={(event) => setNewExpiresAt(event.target.value)} />
        </label>
        <button type="button" className="secondary-button" disabled={busy} onClick={() => void handleCreate()}>
          Создать короткую ссылку
        </button>
      </div>
    </div>
  )
}
