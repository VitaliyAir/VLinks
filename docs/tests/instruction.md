# VLinks — демо-стенд: инструкция для тестов

- Версия: **2026-12-03**
- Статус: **стенд работает, оставлен для тестов**
- Артефакты: `D:\Family\Developer\ai\wsp\vlinks-demo\`
- Паспорт стенда: `D:\Family\Developer\ai\wsp\vlinks-demo\DEMO_STAND.md`
- Краткая инструкция: `D:\Family\Developer\ai\wsp\vlinks-demo\README.md`

## 1. Назначение и границы

Отдельный экземпляр VLinks на **своей** базе `vlinksdemo` для проверки интерфейса и
подготовки UserGuide. Данные вымышленные.

Что не затрагивается:

- рабочая БД `vlinksdb` (в ней 20 ссылок);
- рабочие контейнеры `vapps-vlinks-api` / `vapps-vlinks-ui` на портах 5210/5177;
- исходный код VLinks: ветка `dev`, код не менялся; добавлены только файлы в `docs/tests`.

## 2. Паспорт

| Поле | Значение |
|---|---|
| **Цель** | Проверка UI и материалы UserGuide на вымышленных данных, без влияния на рабочий стенд |
| **База** | `vlinksdemo` в `postgres_db` (PostgreSQL 18 / pgvector), миграции EF при старте |
| **Порты** | UI `http://localhost:5178`, API `http://localhost:5211` (только loopback) |
| **Пользователь** | Keycloak `VEco` → `vlinks.demo`, роль `Owner` |
| **Обслуживание** | [§ 8](#8-обслуживание) |

## 3. Доступ

| Что | Значение |
|---|---|
| UI | http://localhost:5178 |
| API | http://localhost:5211 |
| Короткие ссылки | `http://localhost:5211/{code}`, пример — http://localhost:5211/dotnet |
| Логин | `vlinks.demo` |
| Пароль | выдан владельцу в чате 03.12.2026; в репозитории не хранится |
| Сброс пароля | `& 'D:\Family\Developer\ai\wsp\vlinks-demo\configure-keycloak.ps1' -Password '<новый>'` |

При входе приложение перенаправляет в Keycloak. Если открыть `127.0.0.1` вместо
`localhost`, redirect URI не совпадёт — используйте именно `http://localhost:5178`.

## 4. Инфраструктура

| Компонент | Значение |
|---|---|
| UI-контейнер | `vlinks-demo-ui`, образ `vapps/vlinks-ui`, `127.0.0.1:5178 → 80` |
| API-контейнер | `vlinks-demo-api`, образ `vapps/vlinks-api`, `127.0.0.1:5211 → 8080` |
| Сеть | `vlinks-demo-net`; API имеет alias `vlinks-api` для nginx UI |
| Политика | `restart unless-stopped` |
| БД | `vlinksdemo` в контейнере `postgres_db`, `localhost:5432`; пользователь `postgres` |
| Секрет БД | `VPOSTGRES_PWD` в `D:\Family\Developer\VDocker\.env`, в эту инструкцию не копируется |
| Keycloak | `keycloak-server`, `http://localhost:8083`, realm `VEco`, клиент `vlinks` |
| Keycloak-пользователь | `vlinks.demo`, id `92815af4-fbac-4b90-bfbf-7f23e2ba49e7` |

В клиенте `vlinks` аддитивно добавлены:

- redirect URI `http://localhost:5178/*`;
- post-logout redirect `http://localhost:5178/*`;
- web origin `http://localhost:5178`.

Запись рабочего стенда `http://localhost:5177/*` сохранена.

## 5. Данные

| Сущность | Количество |
|---|---|
| Папки | 9 |
| Ссылки | 25: 22 активных + 3 в архиве |
| Избранное | 5 |
| Короткие ссылки | 7: 6 активных + 1 выключенная |
| Переходы | 113 (включая ботов; боты скрыты в UI) |

Структура папок:

- Разработка → Frontend, Backend → .NET
- Дизайн
- Чтение → Статьи
- Работа
- Путешествия

Короткие ссылки:

| Код | Переходы | Состояние |
|---|---|---|
| `dotnet` | 34 | активна |
| `gh-aspnet` | 12 | активна |
| `mdn` | 18 | активна |
| `hn` | 11 | активна |
| `figma` | 7 | активна |
| `trip` | 5 | активна |
| `old-aspnet` | 0 | выключена |

Ссылки без папки: `TypeScript: Documentation`, `The Rust Programming Language`.

## 6. Сценарии проверки

Ниже — минимальный smoke-набор. После изменяющих действий счётчики могут увеличиваться.

| # | Проверка | Шаги | Ожидание |
|---|---|---|---|
| 1 | Вход | Открыть UI → Keycloak → `vlinks.demo` + пароль | В шапке `vlinks.demo`, раздел «Все ссылки», 22 активные ссылки |
| 2 | Разделы | «Избранное», «Без папки» | Избранное — 5; без папки — 2 |
| 3 | Папки | Открыть Frontend | Заголовок «Разработка / Frontend», 4 активные ссылки; в сайдбаре счётчик 6 с архивными |
| 4 | Поиск | Ввести `documentation` | 4 результата: TypeScript, EF Core, PostgreSQL, Keycloak |
| 5 | Тег | Выбрать `frontend` | 5 активных ссылок; появляется чип/фильтр |
| 6 | Архив | Включить «Архив» | 3 ссылки: старый Хабр, Bootstrap 4.6, jQuery API |
| 7 | Сохранение | Вставить тестовый URL, заполнить название/папку/теги, нажать «Сохранить» | Уведомление «Ссылка сохранена», новая строка сверху; повтор того же URL — «уже была сохранена» |
| 8 | Карточка | У GitHub открыть «Подробнее…» | Метаданные, теги, 3 короткие ссылки (`dotnet`, `gh-aspnet`, `old-aspnet`), 51 переход, таблица переходов; редактирование сохраняется |
| 9 | Короткий редирект | `curl.exe -s -o NUL -w "%{http_code} %{redirect_url}" http://localhost:5211/dotnet` | `302` и `https://github.com/dotnet/aspnetcore`; счётчик `dotnet` +1 |
| 10 | Создание папки | «+» у «Папки» → имя и иконка → «Сохранить» | Папка появляется в дереве; пустую папку можно удалить |
| 11 | Мобильный вид | 390×844 | Шапка, форма сохранения, сайдбар и список перестраиваются; ничего не обрезано |
| 12 | API без токена | `curl.exe -s -o NUL -w "%{http_code}" http://localhost:5211/api/VLinks` | `401` |

После сценария 7 тестовую ссылку лучше удалить, чтобы не менять демо-набор;
после сценария 9 счётчик изменится — это нормально.

## 7. Артефакты

| Что | Где |
|---|---|
| Скриншоты (11) | `D:\Family\Developer\ai\wsp\vlinks-demo\screenshots\` |
| GIF | `D:\Family\Developer\ai\wsp\vlinks-demo\vlinks-demo.gif` — 14,3 с, 1280×720, 10 экранов |
| Паспорт | `D:\Family\Developer\ai\wsp\vlinks-demo\DEMO_STAND.md` |
| README стенда | `D:\Family\Developer\ai\wsp\vlinks-demo\README.md` |
| Seed | `D:\Family\Developer\ai\wsp\vlinks-demo\seed.sql` |
| Скрипты | `start-demo.ps1`, `configure-keycloak.ps1`, `capture\shots.mjs`, `build_gif_slides.py` |
| UserGuide | `..\userguide\UserGuide.md`, картинки — `..\userguide\images\` |
| DevOps | `..\devops\README.md` |
| Статус | `D:\Family\Developer\ai\daily\role_status.md` §6 |

## 8. Обслуживание

| Операция | Команда |
|---|---|
| Состояние | `docker ps --filter name=vlinks-demo` |
| Рестарт | `docker restart vlinks-demo-api vlinks-demo-ui` |
| Остановить | `docker stop vlinks-demo-api vlinks-demo-ui` |
| Поднять | `docker start vlinks-demo-api vlinks-demo-ui` |
| Логи API | `docker logs -f --tail 100 vlinks-demo-api` |
| Логи UI | `docker logs -f --tail 100 vlinks-demo-ui` |
| Пересоздать | `D:\Family\Developer\ai\wsp\vlinks-demo\start-demo.ps1` — данные сохраняются |
| Полный сброс | `D:\Family\Developer\ai\wsp\vlinks-demo\start-demo.ps1 -Reset` — удаляет только `vlinksdemo` и демо-контейнеры |
| Повторный сид | `seed.sql` + `user-id.txt` (см. README стенда) |
| Сброс пароля Keycloak | `configure-keycloak.ps1 -Password '<новый>'` |

Если пересоздаётся **только API**, UI-nginx может держать старый IP — перезапустите UI:

```powershell
docker restart vlinks-demo-ui
```

Проверка после рестарта:

```powershell
curl.exe -s -o NUL -w "ui=%{http_code}`n"  http://localhost:5178/
curl.exe -s -o NUL -w "api=%{http_code}`n" http://localhost:5211/api/VLinks
```

## 9. Ограничения

- Все данные вымышленные; favicon — встроенные data-URI.
- Короткие ссылки используют порт 5211, а не общий 5210.
- GIF — тур по 10 экранам, а не видеозапись с курсором.
- Клиент `vlinks` в Keycloak общий с рабочим стендом; изменения только добавляющие.
- Пароль демо-пользователя в репозитории не хранится.
- Стенд не предназначен для продакшена.

## 10. Связанные документы

- [Паспорт стенда](D:/Family/Developer/ai/wsp/vlinks-demo/DEMO_STAND.md)
- [README стенда](D:/Family/Developer/ai/wsp/vlinks-demo/README.md)
- [UserGuide](../userguide/UserGuide.md)
- [DevOps](../devops/README.md)
- [Статус команды](D:/Family/Developer/ai/daily/role_status.md#L160)
