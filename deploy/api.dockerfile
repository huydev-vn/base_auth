# syntax=docker/dockerfile:1
# Image api (GD2-TK-01, KTB-BFF-04). Context build = goc repo:
#   docker build -f deploy/api.dockerfile -t ghcr.io/huydev-vn/baseauth-api:<tag> .
# Image co so: chinh thuc Microsoft (ADR-0007 QD 9). Runtime chiseled: khong shell, khong trinh quan ly goi, user khong root.

FROM mcr.microsoft.com/dotnet/sdk:10.0.404@sha256:8c6edfb26c85153f236d26efebd9ad349aec403583f343f201ee67838b23658d AS build
WORKDIR /src
COPY global.json nuget.config ./
COPY src/backend ./src/backend
# Khoa phien ban goi (RestoreLockedMode). Buoc xuat ma loi cho frontend (DT-I18N-03) tat: chi can DLL, tep sinh da commit.
RUN dotnet publish src/backend/Hosts/BaseAuth.Api/BaseAuth.Api.csproj \
      --configuration Release \
      --output /app \
      -p:RestoreLockedMode=true \
      -p:ContinuousIntegrationBuild=true \
      -p:XuatMaLoiQuyenHanGiaTri=false \
      -p:UseAppHost=false \
      -p:DebugType=none

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra@sha256:c8dd08a50d8ffd19bd8da72edee05a7ac15b486a5b1869cf46fdb370bf1fbc76 AS runtime
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
# 1654 = APP_UID cua image chiseled (khong root). Khong khai bao HEALTHCHECK: giam sat /health/live, /health/ready tu ngoai container.
USER 1654:1654
ENTRYPOINT ["dotnet", "BaseAuth.Api.dll"]
