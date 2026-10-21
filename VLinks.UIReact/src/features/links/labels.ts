import { ClickSource, DeviceType, LinkSource } from '../../api/types'

export const linkSourceLabel: Record<LinkSource, string> = {
  [LinkSource.Manual]: 'добавлена вручную',
  [LinkSource.BrowserExtension]: 'из расширения',
  [LinkSource.Api]: 'через API',
  [LinkSource.Import]: 'импорт',
}

export const clickSourceLabel: Record<ClickSource, string> = {
  [ClickSource.ShortLink]: 'Короткая ссылка',
  [ClickSource.App]: 'Приложение',
  [ClickSource.Extension]: 'Расширение',
}

export const deviceTypeLabel: Record<DeviceType, string> = {
  [DeviceType.Unknown]: '—',
  [DeviceType.Desktop]: 'Компьютер',
  [DeviceType.Mobile]: 'Телефон',
  [DeviceType.Tablet]: 'Планшет',
  [DeviceType.Bot]: 'Бот',
}

export function formatDateTime(iso: string): string {
  return new Date(iso).toLocaleString('ru-RU', { dateStyle: 'short', timeStyle: 'short' })
}

export function formatRelative(iso: string): string {
  const minutes = Math.round((Date.now() - new Date(iso).getTime()) / 60000)
  if (minutes < 1) {
    return 'только что'
  }
  if (minutes < 60) {
    return `${minutes} мин назад`
  }
  const hours = Math.round(minutes / 60)
  if (hours < 24) {
    return `${hours} ч назад`
  }
  const days = Math.round(hours / 24)
  if (days < 30) {
    return `${days} дн назад`
  }
  return new Date(iso).toLocaleDateString('ru-RU')
}

// Значение для <input type="datetime-local"> в местном времени ('' — не задано).
export function toLocalInput(iso: string | null): string {
  if (!iso) {
    return ''
  }
  const date = new Date(iso)
  return new Date(date.getTime() - date.getTimezoneOffset() * 60000).toISOString().slice(0, 16)
}

// "dotnet, ef  #tools" -> ["dotnet", "ef", "tools"]; регистр приводит сервер.
export function parseTags(text: string): string[] {
  return text
    .split(/[,\s]+/)
    .map((tag) => tag.trim().replace(/^#/, ''))
    .filter((tag) => tag.length > 0)
}
