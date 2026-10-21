export function isHttpUrl(text: string): boolean {
  return /^https?:\/\/\S+$/i.test(text.trim())
}

// Адрес без схемы ("example.com/page") получает https://.
export function withScheme(raw: string): string {
  const text = raw.trim()
  if (text === '' || /^[a-z][a-z0-9+.-]*:/i.test(text)) {
    return text
  }
  return `https://${text}`
}
