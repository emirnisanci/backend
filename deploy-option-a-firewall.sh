#!/bin/bash
# OPTION A: SQL Server Firewall Açıldıktan Sonra Kullan
# Jenkins server'dan direkt SQL Server'a bağlanır

set -e

export PATH="$PATH:/home/jenkins/.dotnet/tools"

APP_NAME="planin-api.service"
TARGET_DIR="/home/apps/planin-api"
JENKINS_USER="jenkins"

echo "==> Servisi durdur"
sudo systemctl stop "${APP_NAME}" || true

echo "==> Jenkins WORKSPACE'e gir"
cd "$WORKSPACE"

echo "==> dotnet restore"
dotnet restore

echo "==> EF migration uygula"
# Environment variable set et (Internal network IP)
export ConnectionStrings__DefaultConnection="Server=10.10.41.2;Database=PlanInDb;User Id=planin_app;Password=Pk9mL2xT5vR8nQ4wZ3cH;TrustServerCertificate=True;"
export ASPNETCORE_ENVIRONMENT="Production"

# Migration komutunu workspace root'tan çalıştır
dotnet ef database update \
  --project PlanIn.DataAccess/PlanIn.DataAccess.csproj \
  --startup-project PlanInAPI/PlanIn.API.csproj \
  --verbose

echo "==> Solution build"
dotnet build PlanInAPI.sln -c Release

echo "==> Eski dosyaları temizle"
sudo find "$TARGET_DIR" -maxdepth 1 -type f \
  ! -name 'run-api.sh' \
  ! -name 'web.config' \
  -delete

echo "==> Publish"
sudo dotnet publish ./PlanInAPI/PlanIn.API.csproj \
  -c Release \
  -r linux-x64 \
  --self-contained false \
  -o "$TARGET_DIR"

echo "==> Ownership düzelt"
sudo chown -R ${JENKINS_USER}:${JENKINS_USER} "$TARGET_DIR"

echo "==> Servisi başlat"
sudo systemctl start "${APP_NAME}"

echo "==> Servis durumu"
sudo systemctl status "${APP_NAME}" --no-pager || true

echo "==> Deploy tamam."
