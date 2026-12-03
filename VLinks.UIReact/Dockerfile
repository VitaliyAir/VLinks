# VLinks UI: сборка Vite, раздаёт nginx, /api проксируется в контейнер API.
# Контекст сборки: VLinks.UIReact. Настройки OIDC вшиваются при сборке (build arguments).

FROM node:22-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
ARG VITE_OIDC_AUTHORITY=http://localhost:8083/realms/VEco
ARG VITE_OIDC_CLIENT_ID=vlinks
# Версия и коммит приходят build-arg'ами от scripts/release.ps1; в UI пока не выводятся,
# но доступны как VITE_APP_VERSION/VITE_APP_COMMIT и попадают в labels.
ARG APP_VERSION=0.0.0
ARG APP_COMMIT=
ENV VITE_OIDC_AUTHORITY=$VITE_OIDC_AUTHORITY \
    VITE_OIDC_CLIENT_ID=$VITE_OIDC_CLIENT_ID \
    VITE_APP_VERSION=$APP_VERSION \
    VITE_APP_COMMIT=$APP_COMMIT
RUN npm run build

FROM nginx:1.27-alpine

ARG APP_VERSION=0.0.0
ARG APP_COMMIT=
LABEL org.opencontainers.image.title="VLinks UI" \
      org.opencontainers.image.version="$APP_VERSION" \
      org.opencontainers.image.revision="$APP_COMMIT"

COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
