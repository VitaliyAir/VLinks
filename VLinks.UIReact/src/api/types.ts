// Ручные TS-зеркала DTO бэкенда (VLinks.Application/*/Common). ASP.NET Core сериализует enum-поля
// числами и свойства в camelCase; значения enum скопированы из VLinks.Domain/Enums.
// "const object + union type" вместо `enum` — tsconfig.app.json включает erasableSyntaxOnly.

export const LinkSource = {
  Manual: 0,
  BrowserExtension: 1,
  Api: 2,
  Import: 3,
} as const
export type LinkSource = (typeof LinkSource)[keyof typeof LinkSource]

export const MetadataStatus = {
  Pending: 0,
  Fetched: 1,
  Failed: 2,
  Skipped: 3,
} as const
export type MetadataStatus = (typeof MetadataStatus)[keyof typeof MetadataStatus]

export const ClickSource = {
  ShortLink: 0,
  App: 1,
  Extension: 2,
} as const
export type ClickSource = (typeof ClickSource)[keyof typeof ClickSource]

export const DeviceType = {
  Unknown: 0,
  Desktop: 1,
  Mobile: 2,
  Tablet: 3,
  Bot: 4,
} as const
export type DeviceType = (typeof DeviceType)[keyof typeof DeviceType]

// Тело ошибки API (Domain.Abstractions.Error).
export interface ApiErrorBody {
  code: string
  description: string
}

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface LinkListItem {
  id: string
  url: string
  domain: string
  title: string | null
  description: string | null
  faviconUrl: string | null
  previewImageUrl: string | null
  tags: string[]
  isFavorite: boolean
  isArchived: boolean
  folderId: string | null
  metadataStatus: MetadataStatus
  createdAt: string
}

export interface ShortLink {
  id: string
  linkId: string
  code: string
  shortUrl: string
  isCustomCode: boolean
  isActive: boolean
  expiresAt: string | null
  createdAt: string
  clickCount: number
  lastClickedAt: string | null
}

export interface LinkDetail extends LinkListItem {
  selectedText: string | null
  source: LinkSource
  updatedAt: string
  clickCount: number
  lastClickedAt: string | null
  shortLinks: ShortLink[]
}

export interface LinksFilter {
  folderId: string | null
  withoutFolder: boolean
  isFavorite: boolean | null
  tag: string | null
  domain: string | null
  search: string | null
  isArchived: boolean
}

export interface SaveLinkRequest {
  url: string
  title?: string | null
  description?: string | null
  tags?: string[] | null
  folderId?: string | null
  source?: LinkSource
  createShortLink?: boolean
}

export interface SaveLinkResponse {
  id: string
  isNew: boolean
  shortCode: string | null
  shortUrl: string | null
}

export interface UpdateLinkRequest {
  title: string | null
  description: string | null
  tags: string[]
}

export interface TagCount {
  tag: string
  count: number
}

export interface Click {
  id: number
  source: ClickSource
  shortLinkId: string | null
  shortCode: string | null
  clickedAt: string
  ipAddress: string | null
  referer: string | null
  browser: string | null
  os: string | null
  deviceType: DeviceType
  countryCode: string | null
}

export interface Folder {
  id: string
  name: string
  icon: string | null
  parentId: string | null
  orderIndex: number
  linkCount: number
}

export interface CreateFolderRequest {
  name: string
  icon: string | null
  parentId: string | null
}

export interface UpdateFolderRequest {
  name: string
  icon: string | null
}
