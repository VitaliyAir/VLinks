# VGoalsPlanner — параметры для системного промта

Источник промта: [DemoStand_SystemPrompt.md](D:/Family/Developer/ai/templates/DemoStand_SystemPrompt.md#L1)

Скопировать блок ниже в сообщение оператора (раздел «Шаблон сообщения оператора»).
Это параметры задачи, а не подтверждение, что стенд уже развёрнут.

Локальные значения (строка подключения, пароли, client secret) — в
[test_data_sensitive.md](test_data_sensitive.md); файл игнорируется git (`*data_sensitive*`).

```text
PRODUCT: VGoalsPlanner
PROJECT_ROOT: D:\Family\Developer\VGoalsPlanner
ARTIFACTS_ROOT: D:\Family\Developer\VGoalsPlanner\docs\userguide
STATUS_FILE: D:\Family\Developer\ai\daily\role_status.md
ROLE_FILE: нет
RUNTIME: Docker (vapps/vgplanner-api + vapps/vgplanner-ui) + существующие postgres_db и keycloak-server
DB_NAME: vgplanner_demo
DB_ADMIN_SECRET_REF: D:\Family\Developer\VDocker\.env -> VPOSTGRES_PWD (значение не передавать)
API_PORT: 5017
UI_PORT: 5174
PUBLIC_HOST: localhost
IDP: Keycloak, REALM: VEco, CLIENT_ID: vgplanner, REQUIRED_ROLE: Owner
DEMO_USER: ivattest
FEATURES: дерево целей, создание цели/задачи, планирование дня/недели/месяца, журнал и история, статистика, поиск/фильтры, вложения
BROWSER_TOOL: CDP/Playwright
DESKTOP_VIEWPORT: 1600x1000
MOBILE_VIEWPORT: 390x844
GIF_SPEC: 10-15s, 8-12 fps, 1280x720, <8 MB
ОГРАНИЧЕНИЯ: не трогать vgplannerdb и рабочие контейнеры на 5173/5016; только вымышленные данные; пароль в файлы не писать.
```

## Перед запуском

- Проверить, что `5017` и `5174` свободны; при занятости выбрать следующие и
  зафиксировать в паспорте.
- Проверить, существует ли `vgplanner_demo` и кому принадлежат данные. Если стенд уже
  есть — переиспользовать, не создавать дубль.
- Пароль `ivattest` в файлах не хранится. Если он неизвестен — перевыпустить у владельца
  realm или использовать отдельного демо-пользователя. Проверить, что у пользователя есть
  клиентская роль `Owner` клиента `vgplanner` (иначе API ответит `401/403`).
- `vgplannerdb` и рабочие контейнеры на `5016/5173` не трогать.
- `ARTIFACTS_ROOT` уже содержит действующий UserGuide и изображения; перед перезаписью
  проверить актуальность и версию.
- В `STATUS_FILE` добавить/обновить строку Frontend и ссылку на `DEMO_STAND.md`, не
  дублируя паспорт.
