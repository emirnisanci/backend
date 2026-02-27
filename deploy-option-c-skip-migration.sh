#!/bin/bash
# OPTION C: Migration'ı Skip Et - Manuel Çalıştır
# Jenkins sadece build/deploy yapar, migration manuel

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

echo "⚠️  Migration SKIP edildi - Manuel çalıştır!"
echo "    ssh your-server"
echo "    cd /home/apps/planin-api"
echo "    export ConnectionStrings__DefaultConnection='...'"
echo "    dotnet ef database update"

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
echo "⚠️  ÖNEMLİ: Migration'ı production server'da manuel çalıştır!"
