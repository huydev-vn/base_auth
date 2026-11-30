# syntax=docker/dockerfile:1
# Image bff (GD2-TK-01, KTB-BFF-04): build frontend Angular (Node 24) roi chep vao wwwroot cua host Bff; khong image rieng cho frontend.
#   docker build -f deploy/bff.dockerfile -t ghcr.io/huydev-vn/baseauth-bff:<tag> .
# Node chi co o giai doan build frontend (ADR-0007 QD 9); runtime la ASP.NET Core chiseled, khong shell, user khong root.

FROM node:24.22.3-alpine AS frontend
WORKDIR /src/src/frontend
COPY src/frontend/package.json src/frontend/package-lock.json ./
RUN npm ci
COPY src/frontend ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0.404 AS build
WORKDIR /src
COPY global.json nuget.config ./
COPY src/backend ./src/backend
RUN dotnet publish src/backend/Hosts/BaseAuth.Bff/BaseAuth.Bff.csproj \
      --configuration Release \
      --output /app \
      -p:RestoreLockedMode=true \
      -p:ContinuousIntegrationBuild=true \
      -p:UseAppHost=false \
      -p:DebugType=none
# Bang chung buoc build: bundle Angular co trong wwwroot (nghiem thu GD2-TK-01), thieu thi build that bai.
COPY --from=frontend /src/src/frontend/dist/base-auth-frontend/browser /app/wwwroot
RUN test -f /app/wwwroot/index.html

FROM mcr.microsoft.com/dotnet/aspnet:10.0.15-noble-chiseled AS runtime
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER 1654:1654
ENTRYPOINT ["dotnet", "BaseAuth.Bff.dll"]
