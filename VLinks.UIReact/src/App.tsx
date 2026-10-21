import { useCallback, useEffect, useRef, useState } from 'react'
import { useAuth } from 'react-oidc-context'
import { errorText } from './api/errors'
import { getFolders } from './api/foldersApi'
import type { Folder } from './api/types'
import { NoticeList } from './components/Notice'
import type { NoticeData, Notify } from './components/Notice'
import { FolderSidebar } from './features/folders/FolderSidebar'
import { LinkList } from './features/links/LinkList'
import { SaveLinkBar } from './features/links/SaveLinkBar'
import type { Section } from './features/section'
import './App.css'

function App() {
  const auth = useAuth()
  const [section, setSection] = useState<Section>({ kind: 'all' })
  const [folders, setFolders] = useState<Folder[]>([])
  const [linksVersion, setLinksVersion] = useState(0)
  const [notices, setNotices] = useState<NoticeData[]>([])
  const nextNoticeId = useRef(1)

  const notify = useCallback<Notify>((text, options) => {
    const id = nextNoticeId.current++
    const kind = options?.kind ?? 'info'
    setNotices((current) => [...current, { id, text, kind, copy: options?.copy }])
    window.setTimeout(() => setNotices((current) => current.filter((n) => n.id !== id)), kind === 'error' ? 10000 : 6000)
  }, [])

  const reloadFolders = useCallback(async () => {
    try {
      const list = await getFolders()
      setFolders(list)
      // Выбранная папка удалена — возвращаемся ко всем ссылкам.
      setSection((current) =>
        current.kind === 'folder' && !list.some((f) => f.id === current.folderId) ? { kind: 'all' } : current,
      )
    } catch (error) {
      notify(errorText(error), { kind: 'error' })
    }
  }, [notify])

  useEffect(() => {
    void reloadFolders()
  }, [reloadFolders])

  // Любое изменение ссылок: перечитать список и счётчики папок.
  const handleLinksChanged = useCallback(() => {
    setLinksVersion((version) => version + 1)
    void reloadFolders()
  }, [reloadFolders])

  return (
    <div className="app">
      <header className="app-header">
        <div className="app-logo">VLinks</div>
        <div className="app-user">
          <span>{auth.user?.profile.preferred_username}</span>
          <button type="button" onClick={() => void auth.signoutRedirect()}>
            Выйти
          </button>
        </div>
      </header>

      <div className="app-save">
        <SaveLinkBar
          folders={folders}
          folderId={section.kind === 'folder' ? section.folderId : null}
          onSaved={handleLinksChanged}
          notify={notify}
        />
      </div>

      <div className="app-body">
        <FolderSidebar
          folders={folders}
          section={section}
          onSelect={setSection}
          onFoldersChanged={reloadFolders}
          notify={notify}
        />
        <main className="app-main">
          <LinkList
            section={section}
            folders={folders}
            version={linksVersion}
            onLinksChanged={handleLinksChanged}
            onSelectSection={setSection}
            notify={notify}
          />
        </main>
      </div>

      <NoticeList notices={notices} onDismiss={(id) => setNotices((current) => current.filter((n) => n.id !== id))} />
    </div>
  )
}

export default App
