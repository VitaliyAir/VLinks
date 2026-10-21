import { Globe, Star } from 'lucide-react'
import { recordOpen } from '../../api/linksApi'
import { MetadataStatus } from '../../api/types'
import type { Folder, LinkListItem } from '../../api/types'
import { ActionMenu } from '../../components/ActionMenu'
import { FolderIcon } from '../../components/FolderIcon'
import { formatRelative } from './labels'

interface LinkRowProps {
  link: LinkListItem
  /** Папка ссылки от корня; пусто — не показывать (нет папки или это текущая папка). */
  folderTrail: Folder[]
  onOpenDetail: () => void
  onToggleFavorite: () => void
  onMove: () => void
  onToggleArchive: () => void
  onRefresh: () => void
  onDelete: () => void
  onTagClick: (tag: string) => void
  onDomainClick: (domain: string) => void
  onFolderClick: (folderId: string) => void
}

export function LinkRow({
  link,
  folderTrail,
  onOpenDetail,
  onToggleFavorite,
  onMove,
  onToggleArchive,
  onRefresh,
  onDelete,
  onTagClick,
  onDomainClick,
  onFolderClick,
}: LinkRowProps) {
  const title = link.title?.trim() || link.url

  return (
    <li className="link-row">
      <span className="link-favicon">
        {link.faviconUrl ? (
          <img
            src={link.faviconUrl}
            alt=""
            width={16}
            height={16}
            loading="lazy"
            onError={(event) => {
              event.currentTarget.style.visibility = 'hidden'
            }}
          />
        ) : (
          <Globe size={16} aria-hidden="true" />
        )}
      </span>

      <div className="link-main">
        {/* Обычная ссылка (копирование адреса, средняя кнопка), открытие считается как переход из приложения. */}
        <a
          className="link-title"
          href={link.url}
          target="_blank"
          rel="noopener noreferrer"
          title={link.url}
          onClick={() => recordOpen(link.id)}
          onAuxClick={(event) => {
            if (event.button === 1) {
              recordOpen(link.id)
            }
          }}
        >
          {title}
        </a>
        {link.metadataStatus === MetadataStatus.Pending && <span className="link-pending">загрузка…</span>}
        <div className="link-meta">
          <button type="button" className="link-chip" onClick={() => onDomainClick(link.domain)}>
            {link.domain}
          </button>
          {folderTrail.length > 0 && (
            <span className="link-folder">
              <FolderIcon icon={folderTrail[folderTrail.length - 1].icon} size={12} />
              {folderTrail.map((folder, index) => (
                <span key={folder.id}>
                  {index > 0 && <span className="crumb-sep">/</span>}
                  <button type="button" className="link-chip" onClick={() => onFolderClick(folder.id)}>
                    {folder.name}
                  </button>
                </span>
              ))}
            </span>
          )}
          {link.tags.map((tag) => (
            <button key={tag} type="button" className="link-chip link-tag" onClick={() => onTagClick(tag)}>
              #{tag}
            </button>
          ))}
          <span>{formatRelative(link.createdAt)}</span>
        </div>
      </div>

      <button
        type="button"
        className={`icon-button link-star${link.isFavorite ? ' active' : ''}`}
        title={link.isFavorite ? 'Убрать из избранного' : 'В избранное'}
        aria-label={link.isFavorite ? 'Убрать из избранного' : 'В избранное'}
        aria-pressed={link.isFavorite}
        onClick={onToggleFavorite}
      >
        <Star size={16} fill={link.isFavorite ? 'currentColor' : 'none'} />
      </button>

      <ActionMenu
        items={[
          { label: 'Подробнее…', onClick: onOpenDetail },
          { label: 'Переместить…', onClick: onMove },
          { label: link.isArchived ? 'Вернуть из архива' : 'В архив', onClick: onToggleArchive },
          { label: 'Обновить заголовок и иконку', onClick: onRefresh },
          { label: 'Удалить', onClick: onDelete, danger: true },
        ]}
      />
    </li>
  )
}
