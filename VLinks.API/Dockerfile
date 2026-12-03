# VLinks API. Контекст сборки: папка решения (D:\Family\Developer\VLinks), например
#   docker build -f VLinks.API/Dockerfile -t vlinks-api .
# Запускается из D:\Family\Developer\VDocker\docker-compose.yml.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Общие MSBuild-свойства и файл версии API — до restore, чтобы Version была одинаковой
# на всех шагах. Версия читается из VLinks.API/version.txt (см. Directory.Build.props).
COPY Directory.Build.props ./
COPY VLinks.API/version.txt VLinks.API/

# Сначала только файлы проектов: слой restore переиспользуется, пока меняется только код.
COPY VLinks.Domain/VLinks.Domain.csproj VLinks.Domain/
COPY VLinks.Application/VLinks.Application.csproj VLinks.Application/
COPY VLinks.Infrastructure/VLinks.Infrastructure.csproj VLinks.Infrastructure/
COPY VLinks.API/VLinks.API.csproj VLinks.API/
RUN dotnet restore VLinks.API/VLinks.API.csproj

COPY VLinks.Domain/ VLinks.Domain/
COPY VLinks.Application/ VLinks.Application/
COPY VLinks.Infrastructure/ VLinks.Infrastructure/
COPY VLinks.API/ VLinks.API/

ARG APP_VERSION=
ARG APP_COMMIT=
# ${APP_VERSION:+-p:Version=$APP_VERSION} подставляется только при переданном аргументе;
# без него версия остаётся прочитанной из version.txt.
RUN dotnet publish VLinks.API/VLinks.API.csproj -c Release --no-restore -o /app/publish -p:UseAppHost=false \
    -p:SourceRevisionId=$APP_COMMIT ${APP_VERSION:+-p:Version=$APP_VERSION}

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

# Только для labels образа; авторитетная версия — в сборке и в GET /api/version.
ARG APP_VERSION=0.0.0
ARG APP_COMMIT=
LABEL org.opencontainers.image.title="VLinks API" \
      org.opencontainers.image.version="$APP_VERSION" \
      org.opencontainers.image.revision="$APP_COMMIT"

WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Docker
EXPOSE 8080
ENTRYPOINT ["dotnet", "VLinks.API.dll"]
