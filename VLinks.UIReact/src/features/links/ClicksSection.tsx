import { useEffect, useState } from 'react'
import { errorText } from '../../api/errors'
import { getLinkClicks } from '../../api/linksApi'
import { ClickSource } from '../../api/types'
import type { Click, PagedResult } from '../../api/types'
import type { Notify } from '../../components/Notice'
import { clickSourceLabel, deviceTypeLabel, formatDateTime } from './labels'

const PAGE_SIZE = 20

// Переходы по ссылке: короткие ссылки (с IP и Referer) и открытия из приложения; боты скрыты по умолчанию.
export function ClicksSection({ linkId, notify }: { linkId: string; notify: Notify }) {
  const [includeBots, setIncludeBots] = useState(false)
  const [page, setPage] = useState(1)
  const [result, setResult] = useState<PagedResult<Click> | null>(null)

  useEffect(() => {
    let cancelled = false
    getLinkClicks(linkId, includeBots, page, PAGE_SIZE)
      .then((data) => {
        if (!cancelled) {
          setResult(data)
        }
      })
      .catch((error: unknown) => {
        if (!cancelled) {
          notify(errorText(error), { kind: 'error' })
        }
      })
    return () => {
      cancelled = true
    }
  }, [linkId, includeBots, page, notify])

  return (
    <div className="detail-section">
      <h3>
        Переходы
        <label className="muted">
          <input
            type="checkbox"
            checked={includeBots}
            onChange={(event) => {
              setIncludeBots(event.target.checked)
              setPage(1)
            }}
          />{' '}
          показать ботов
        </label>
      </h3>

      {!result ? (
        <p className="muted">Загрузка…</p>
      ) : result.items.length === 0 ? (
        <p className="muted">Переходов пока нет.</p>
      ) : (
        <>
          <table className="data-table">
            <thead>
              <tr>
                <th>Время</th>
                <th>Источник</th>
                <th>Браузер / ОС</th>
                <th>Устройство</th>
                <th>Откуда</th>
                <th>IP</th>
              </tr>
            </thead>
            <tbody>
              {result.items.map((click) => (
                <tr key={click.id}>
                  <td>{formatDateTime(click.clickedAt)}</td>
                  <td>
                    {clickSourceLabel[click.source]}
                    {click.source === ClickSource.ShortLink && click.shortCode ? ` (${click.shortCode})` : ''}
                  </td>
                  <td>{[click.browser, click.os].filter(Boolean).join(' / ') || '—'}</td>
                  <td>{deviceTypeLabel[click.deviceType]}</td>
                  <td className="wrap">{click.referer ?? '—'}</td>
                  <td>{click.ipAddress ?? '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
          {result.totalPages > 1 && (
            <div className="pager">
              <button type="button" className="secondary-button" disabled={page <= 1} onClick={() => setPage(page - 1)}>
                Назад
              </button>
              <span>
                Стр. {page} из {result.totalPages}
              </span>
              <button
                type="button"
                className="secondary-button"
                disabled={page >= result.totalPages}
                onClick={() => setPage(page + 1)}
              >
                Вперёд
              </button>
            </div>
          )}
        </>
      )}
    </div>
  )
}
