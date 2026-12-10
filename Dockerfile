# Bygger React-appen och API:t till en enda container. API:t serverar React-appen från wwwroot.
# Används av Render och av docker-compose.yml.

# 1. React-appen
FROM node:24-alpine AS web
WORKDIR /web
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
# Testkontona visas på inloggningssidan i demomiljön. Kontona är påhittade och står i README.
ENV VITE_SHOW_DEMO=true
RUN npm run build

# 2. API:t
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api
WORKDIR /src
COPY backend/src/ServiceRad.Api/ServiceRad.Api.csproj backend/src/ServiceRad.Api/
RUN dotnet restore backend/src/ServiceRad.Api/ServiceRad.Api.csproj
COPY backend/src/ backend/src/
RUN dotnet publish backend/src/ServiceRad.Api/ServiceRad.Api.csproj -c Release -o /app --no-restore

# 3. Det som körs
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=api /app ./
COPY --from=web /web/dist ./wwwroot
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "ServiceRad.Api.dll"]
