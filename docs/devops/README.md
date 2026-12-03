# VLinks — DevOps

Папка: `docs/devops`. Здесь всё, что нужно для локальной сборки и релиза VLinks.
Общий движок релиза — `..\..\..\VDocker\scripts\release.ps1` (`-App vlinks`).

## Что нужно

- Docker Desktop с Linux-контейнерами.
- .NET 10 SDK — если собирать API вне Docker.
- Node 22 — если собирать UI вне Docker.
- PostgreSQL `postgres_db` на `localhost:5432` и Keycloak `keycloak-server` на `localhost:8083`
  (realm `VEco`) — они уже подняты на этой машине.

## Локальная сборка и запуск

Из папки `VDocker`:

```powershell
cd D:\Family\Developer\VDocker

# Поднять VStorage + VLinks (API и UI) в Docker
docker compose --profile vlinks up -d --build

# Только пересобрать образы
docker compose -f docker-compose.yml -f docker-compose.server.yml --profile vlinks build vlinks-api vlinks-ui

# Остановить
docker compose --profile vlinks down
```

Адреса по умолчанию:

| Что | Адрес |
|---|---|
| VLinks UI | http://localhost:5177 |
| VLinks API | http://localhost:5210 |
| VStorage API | http://localhost:5190 (Scalar: `/scalar/v1`) |
| Keycloak | http://localhost:8083 (realm `VEco`) |

Порты берутся из `VDocker\.env` (`VLINKS_UI_PORT`, `VLINKS_API_PORT`, ...). Секреты лежат
только в `VDocker\.env`, в git его быть не должно.

Без Docker (по отдельности):

```powershell
cd D:\Family\Developer\VLinks
dotnet build VLinks.API\VLinks.API.csproj -c Release
dotnet run --project VLinks.API
cd VLinks.UIReact
npm ci
npm run dev
```

## Релиз одной командой

```powershell
cd D:\Family\Developer\VLinks

.\docs\devops\script.ps1              # API и UI: 1.0.0 -> 1.0.1
.\docs\devops\script.ps1 -Target api   # только API
.\docs\devops\script.ps1 -Target ui    # только UI
.\docs\devops\script.ps1 -Part minor   # 1.0.1 -> 1.1.0
.\docs\devops\script.ps1 -SkipBump     # собрать текущие версии без инкремента
.\docs\devops\script.ps1 -SkipBuild    # только теги и архив из готовых образов
.\docs\devops\script.ps1 -DryRun       # показать план, ничего не менять
```

Что делает скрипт:

1. Инкрементит `VLinks.API\version.txt` и/или `VLinks.UIReact\version.txt`.
2. Собирает образы `vapps-vds/vlinks-api` и `vapps-vds/vlinks-ui` через compose
   (`docker-compose.yml` + `docker-compose.server.yml`, профиль `vlinks`).
3. Ставит теги `:latest` и `:<версия>`.
4. Сохраняет архив в `D:\Family\Developer\VDocker\releases\vapps-vlinks-<версия>.tar`
   (если версии API и UI разные — `vapps-vlinks-api<a>-ui<u>.tar`).
5. Печатает `ssh`/`scp`/`docker load`/`compose up` и проверку `curl`.

Версия API отдаётся анонимно: `GET /api/version` → `{ version, commit, builtAt, environment }`.
Версия UI — только в labels образа (`org.opencontainers.image.version`); в интерфейсе она
не показывается.

## Деплой на VDS

Скрипт печатает три команды. Вручную это выглядит так:

```bash
ssh devops@155.212.168.28 "mkdir -p ~/vapps/releases"
scp -i ~/.ssh/vds_ed25519 VDocker/releases/vapps-vlinks-1.0.1.tar devops@155.212.168.28:~/vapps/releases/
ssh devops@155.212.168.28 "docker load -i ~/vapps/releases/vapps-vlinks-1.0.1.tar && cd ~/vapps/deploy && docker compose up -d --force-recreate --pull never --no-build vlinks-api vlinks-ui"
```

Проверка после деплоя:

```bash
curl -fsS https://links.155-212-168-28.sslip.io/api/version
```

## Важно

- `version.txt` — источник истины для версии; не редактируй тег образа вручную.
- Архивы образов большие (~100 МБ), в git их не коммитить: `VDocker\releases\` — локальная папка.
- Секреты (`VLINKS_DB`, client secret) — только в `VDocker\.env`; скрипт их не читает и не печатает.
- Если Docker Desktop не запущен, скрипт остановится с понятной ошибкой до сборки.
