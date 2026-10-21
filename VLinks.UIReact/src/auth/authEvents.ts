// httpClient сообщает о 403 (нет роли Owner у этого приложения), а AuthGate показывает экран "нет доступа".
const forbiddenListeners = new Set<() => void>()

export function onForbidden(listener: () => void): () => void {
  forbiddenListeners.add(listener)
  return () => {
    forbiddenListeners.delete(listener)
  }
}

export function notifyForbidden(): void {
  forbiddenListeners.forEach((listener) => listener())
}

// httpClient сообщает, что API отклоняет даже только что обновлённый токен (401 после обновления) —
// AuthGate показывает экран ошибки входа вместо бесконечных переходов на Keycloak.
const tokenRejectedListeners = new Set<() => void>()

export function onTokenRejected(listener: () => void): () => void {
  tokenRejectedListeners.add(listener)
  return () => {
    tokenRejectedListeners.delete(listener)
  }
}

export function notifyTokenRejected(): void {
  tokenRejectedListeners.forEach((listener) => listener())
}
