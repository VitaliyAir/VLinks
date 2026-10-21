# VLinks API. Контекст сборки: папка решения (D:\Family\Developer\VLinks), например
#   docker build -f VLinks.API/Dockerfile -t vlinks-api .
# Запускается из D:\Family\Developer\VDocker\docker-compose.yml.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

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
RUN dotnet publish VLinks.API/VLinks.API.csproj -c Release --no-restore -o /app/publish -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Docker
EXPOSE 8080
ENTRYPOINT ["dotnet", "VLinks.API.dll"]
