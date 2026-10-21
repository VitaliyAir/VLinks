// Что выбрано слева: раздел или папка.
export type Section =
  | { kind: 'all' }
  | { kind: 'favorites' }
  | { kind: 'noFolder' }
  | { kind: 'folder'; folderId: string }
