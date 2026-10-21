import { Fragment, useCallback, useEffect, useMemo, useRef, useState } from 'react'
import { X } from 'lucide-react'
import { errorText } from '../../api/errors'
import {
  deleteLink,
  getLinks,
  getTags,
  moveLink,
  refreshMetadata,
  setLinkArchived,
  setLinkFavorite,
} from '../../api/linksApi'
import { MetadataStatus } from '../../api/types'
import type { Folder, LinkListItem, LinksFilter, TagCount } from '../../api/types'
import type { Notify } from '../../components/Notice'
import { FolderPickerModal } from '../folders/FolderPickerModal'
import { folderTrail } from '../folders/folderTree'
import type { Section } from '../section'
import { LinkDetailModal } from './LinkDetailModal'
import { LinkRow } from './LinkRow'
import './links.css'

const PAGE_SIZE = 30
const POLL_DELAY_MS = 2500
const MAX_POLLS = 6

interface LinkListProps {
  section: Section
  folders: Folder[]
  version: number
  onLinksChanged: () => void
  onSelectSection: (section: Section) => void
  notify: Notify
}

function sectionTitle(section: Section, folders: Folder[]): string {
  switch (section.kind) {
    case 'favorites':
      return 'Избранное'
    case 'noFolder':
      return 'Без папки'
    case 'folder':
      return folders.find((f) => f.id === section.folderId)?.name ?? 'Папка'
    default:
      return 'Все ссылки'
  }
}

export function LinkList({ section, folders, version, onLinksChanged, onSelectSection, notify }: LinkListProps) {
  const [search, setSearch] = useState('')
  const [appliedSearch, setAppliedSearch] = useState('')
  const [tag, setTag] = useState<string | null>(null)
  const [domain, setDomain] = useState<string | null>(null)
  const [archived, setArchived] = useState(false)
  const [tags, setTags] = useState<TagCount[]>([])
  const [items, setItems] = useState<LinkListItem[]>([])
  const [totalCount, setTotalCount] = useState(0)
  const [page, setPage] = useState(1)
  const [loading, setLoading] = useState(false)
  const [detailId, setDetailId] = useState<string | null>(null)
  const [movingLink, setMovingLink] = useState<LinkListItem | null>(null)
  const polls = useRef(0)

  // Поиск — с небольшой задержкой после ввода.
  useEffect(() => {
    const timer = window.setTimeout(() => setAppliedSearch(search.trim()), 300)
    return () => window.clearTimeout(timer)
  }, [search])

  const filter = useMemo<LinksFilter>(
    () => ({
      folderId: section.kind === 'folder' ? section.folderId : null,
      withoutFolder: section.kind === 'noFolder',
      isFavorite: section.kind === 'favorites' ? true : null,
      tag,
      domain,
      search: appliedSearch || null,
      isArchived: archived,
    }),
    [section, tag, domain, appliedSearch, archived],
  )

  const loadFirstPage = useCallback(async () => {
    setLoading(true)
    try {
      const result = await getLinks(filter, 1, PAGE_SIZE)
      setItems(result.items)
      setTotalCount(result.totalCount)
      setPage(1)
    } catch (error) {
      notify(errorText(error), { kind: 'error' })
    } finally {
      setLoading(false)
    }
  }, [filter, notify])

  // Смена фильтра или изменения ссылок (version) — заново с первой страницы.
  useEffect(() => {
    polls.current = 0
    void loadFirstPage()
  }, [loadFirstPage, version])

  useEffect(() => {
    getTags()
      .then(setTags)
      .catch(() => setTags([]))
  }, [version])

  // Сервер ещё скачивает заголовки — перечитываем, пока есть Pending (не больше MAX_POLLS раз).
  useEffect(() => {
    if (page !== 1 || polls.current >= MAX_POLLS || !items.some((l) => l.metadataStatus === MetadataStatus.Pending)) {
      return
    }
    const timer = window.setTimeout(() => {
      polls.current += 1
      void loadFirstPage()
    }, POLL_DELAY_MS)
    return () => window.clearTimeout(timer)
  }, [items, page, loadFirstPage])

  const loadMore = async () => {
    setLoading(true)
    try {
      const result = await getLinks(filter, page + 1, PAGE_SIZE)
      setItems((current) => [...current, ...result.items])
      setTotalCount(result.totalCount)
      setPage(page + 1)
    } catch (error) {
      notify(errorText(error), { kind: 'error' })
    } finally {
      setLoading(false)
    }
  }

  const run = async (action: () => Promise<unknown>, success?: string) => {
    try {
      await action()
      if (success) {
        notify(success)
      }
      onLinksChanged()
    } catch (error) {
      notify(errorText(error), { kind: 'error' })
    }
  }

  const handleDelete = (link: LinkListItem) => {
    if (!window.confirm(`Удалить ссылку «${link.title || link.url}»? Её короткие ссылки перестанут работать.`)) {
      return
    }
    void run(() => deleteLink(link.id), 'Ссылка удалена')
  }

  const openFolder = (folderId: string) => onSelectSection({ kind: 'folder', folderId })

  // Папку текущего раздела в строках не повторяем.
  const rowTrail = (link: LinkListItem) =>
    link.folderId && !(section.kind === 'folder' && section.folderId === link.folderId)
      ? folderTrail(folders, link.folderId)
      : []

  const headingTrail = section.kind === 'folder' ? folderTrail(folders, section.folderId) : []

  return (
    <section className="link-list">
      <div className="link-list-header">
        <h1>
          {headingTrail.length > 0
            ? headingTrail.map((folder, index) =>
                index < headingTrail.length - 1 ? (
                  <Fragment key={folder.id}>
                    <button type="button" className="crumb-link" onClick={() => openFolder(folder.id)}>
                      {folder.name}
                    </button>
                    <span className="crumb-sep">/</span>
                  </Fragment>
                ) : (
                  <span key={folder.id}>{folder.name}</span>
                ),
              )
            : sectionTitle(section, folders)}
        </h1>
        {totalCount > 0 && <span className="muted">Ссылок: {totalCount}</span>}
      </div>

      <div className="link-toolbar">
        <input
          type="search"
          value={search}
          placeholder="Поиск по заголовку, описанию, адресу…"
          aria-label="Поиск"
          onChange={(event) => setSearch(event.target.value)}
        />
        <select value={tag ?? ''} aria-label="Тег" onChange={(event) => setTag(event.target.value || null)}>
          <option value="">Все теги</option>
          {tags.map((t) => (
            <option key={t.tag} value={t.tag}>
              #{t.tag} ({t.count})
            </option>
          ))}
        </select>
        {domain && (
          <span className="filter-chip">
            {domain}
            <button type="button" className="icon-button" aria-label="Сбросить фильтр по сайту" onClick={() => setDomain(null)}>
              <X size={12} />
            </button>
          </span>
        )}
        <label className="archive-toggle">
          <input type="checkbox" checked={archived} onChange={(event) => setArchived(event.target.checked)} />
          Архив
        </label>
      </div>

      {items.length === 0 ? (
        <p className="link-empty">{loading ? 'Загрузка…' : 'Ссылок нет. Вставьте адрес в строку сверху.'}</p>
      ) : (
        <ul className="link-rows">
          {items.map((link) => (
            <LinkRow
              key={link.id}
              link={link}
              folderTrail={rowTrail(link)}
              onFolderClick={openFolder}
              onOpenDetail={() => setDetailId(link.id)}
              onToggleFavorite={() => void run(() => setLinkFavorite(link.id, !link.isFavorite))}
              onMove={() => setMovingLink(link)}
              onToggleArchive={() =>
                void run(
                  () => setLinkArchived(link.id, !link.isArchived),
                  link.isArchived ? 'Ссылка возвращена из архива' : 'Ссылка перенесена в архив',
                )
              }
              onRefresh={() => void run(() => refreshMetadata(link.id), 'Заголовок и иконка обновляются…')}
              onDelete={() => handleDelete(link)}
              onTagClick={setTag}
              onDomainClick={setDomain}
            />
          ))}
        </ul>
      )}

      {items.length < totalCount && (
        <button type="button" className="secondary-button load-more" disabled={loading} onClick={() => void loadMore()}>
          Загрузить ещё
        </button>
      )}

      {detailId && (
        <LinkDetailModal linkId={detailId} onClose={() => setDetailId(null)} onChanged={onLinksChanged} notify={notify} />
      )}

      {movingLink && (
        <FolderPickerModal
          title={`Переместить «${movingLink.title || movingLink.url}»`}
          folders={folders}
          currentId={movingLink.folderId}
          rootLabel="Без папки"
          onPick={(folderId) => {
            const link = movingLink
            setMovingLink(null)
            void run(() => moveLink(link.id, folderId), 'Ссылка перемещена')
          }}
          onClose={() => setMovingLink(null)}
        />
      )}
    </section>
  )
}
