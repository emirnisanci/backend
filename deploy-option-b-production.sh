#!/bin/bash
# OPTION B: Migration'ı Production Server'da Çalıştır (ÖNERİLEN)
# Jenkins sadece build/publish yapar, migration production'da çalışır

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

echo "==> Migration'ı production'da çalıştır (localhost kullanarak)"
# Production server'da migration çalıştır - localhost üzerinden SQL'e erişir
cd "$TARGET_DIR"
export ConnectionStrings__DefaultConnection="Server=localhost;Database=PlanInDb;User Id=planin_app;Password=Pk9mL2xT5vR8nQ4wZ3cH;TrustServerCertificate=True;"
export ASPNETCORE_ENVIRONMENT="Production"

# EF Core tools'u production'da kullan
dotnet tool install --global dotnet-ef --version 8.0.0 || true
export PATH="$PATH:/home/jenkins/.dotnet/tools"

dotnet ef database update \
  --assembly "$TARGET_DIR/PlanIn.DataAccess.dll" \
  --startup-assembly "$TARGET_DIR/PlanIn.API.dll" \
  --project-dir "$WORKSPACE/PlanIn.DataAccess" \
  --root-namespace PlanIn.DataAccess \
  --verbose

echo "==> Servisi başlat"
sudo systemctl start "${APP_NAME}"

echo "==> Servis durumu"
sudo systemctl status "${APP_NAME}" --no-pager || true

echo "==> Deploy tamam."
