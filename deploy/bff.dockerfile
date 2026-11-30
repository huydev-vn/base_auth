# syntax=docker/dockerfile:1
# Image bff (GD2-TK-01, KTB-BFF-04): build frontend Angular (Node 24) roi chep vao wwwroot cua host Bff; khong image rieng cho frontend.
#   docker build -f deploy/bff.dockerfile -t ghcr.io/huydev-vn/baseauth-bff:<tag> .
# Node chi co o giai doan build frontend (ADR-0007 QD 9); runtime la ASP.NET Core chiseled, khong shell, user khong root.

FROM node:24.22.3-alpine@sha256:116b800c3754b440ee0aa3ed2f20f5bf3d99a554bfd9adeea09ea8017f6e85f5 AS frontend
WORKDIR /src/src/frontend
COPY src/frontend/package.json src/frontend/package-lock.json ./
RUN npm ci
COPY src/frontend ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0.404@sha256:8c6edfb26c85153f236d26efebd9ad349aec403583f343f201ee67838b23658d AS build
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

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra@sha256:c8dd08a50d8ffd19bd8da72edee05a7ac15b486a5b1869cf46fdb370bf1fbc76 AS runtime
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER 1654:1654
ENTRYPOINT ["dotnet", "BaseAuth.Bff.dll"]
