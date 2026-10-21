import { ApiError } from './httpClient'

// Текст для пользователя: описание ошибки API или общее сообщение.
export function errorText(error: unknown): string {
  if (error instanceof ApiError || error instanceof Error) {
    return error.message
  }
  return 'Неизвестная ошибка'
}
