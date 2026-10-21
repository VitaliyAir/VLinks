import { CopyLinkButton } from './CopyLinkButton'
import './notice.css'

export interface NoticeData {
  id: number
  text: string
  kind: 'info' | 'error'
  copy?: string
}

// Показать сообщение внизу справа; copy — текст для кнопки "копировать" (например, короткая ссылка).
export type Notify = (text: string, options?: { kind?: 'info' | 'error'; copy?: string }) => void

export function NoticeList({ notices, onDismiss }: { notices: NoticeData[]; onDismiss: (id: number) => void }) {
  if (notices.length === 0) {
    return null
  }

  return (
    <div className="notice-list" role="status" aria-live="polite">
      {notices.map((notice) => (
        <div key={notice.id} className={`notice notice--${notice.kind}`}>
          <span>{notice.text}</span>
          {notice.copy && <CopyLinkButton text={notice.copy} />}
          <button type="button" className="icon-button" aria-label="Закрыть" onClick={() => onDismiss(notice.id)}>
            ✕
          </button>
        </div>
      ))}
    </div>
  )
}
