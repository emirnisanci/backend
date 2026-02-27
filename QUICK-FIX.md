# 🚨 JENKINS DEPLOYMENT HATA - HIZLI ÇÖZÜM

## Sorun
```
TCP Provider, error: 40 - Could not open a connection to SQL Server
```

Jenkins server'dan SQL Server'a network erişimi yok (firewall).

## 3 Çözüm Seçeneği

### ✅ OPTION C: Migration'ı Skip Et (EN HIZLI - 5 DK)

**Jenkins script'ini değiştir:**

```bash
#!/bin/bash
set -e

export PATH="$PATH:/home/jenkins/.dotnet/tools"

APP_NAME="planin-api.service"
TARGET_DIR="/home/apps/planin-api"

echo "==> Servisi durdur"
sudo systemctl stop "${APP_NAME}" || true

echo "==> Jenkins WORKSPACE'e gir"
cd "$WORKSPACE"

echo "==> dotnet restore"
dotnet restore

# ⚠️ MIGRATION SKIP EDİLDİ - MANUEL ÇALIŞTIRILACAK

echo "==> Solution build"
dotnet build PlanInAPI.sln -c Release

echo "==> Publish"
sudo dotnet publish ./PlanInAPI/PlanIn.API.csproj \
  -c Release \
  -r linux-x64 \
  --self-contained false \
  -o "$TARGET_DIR"

echo "==> Servisi başlat"
sudo systemctl start "${APP_NAME}"

echo "==> Deploy tamam. Migration'ı manuel çalıştır!"
```

**Migration'ı production server'da manuel çalıştır:**

```bash
# SSH ile production server'a bağlan
ssh your-user@your-production-server

# Application directory'e git
cd /home/apps/planin-api

# Connection string set et (Internal network IP: 10.10.41.2)
export ConnectionStrings__DefaultConnection="Server=10.10.41.2;Database=PlanInDb;User Id=planin_app;Password=Pk9mL2xT5vR8nQ4wZ3cH;TrustServerCertificate=True;"

# Migration çalıştır
dotnet ef database update \
  --assembly PlanIn.DataAccess.dll \
  --startup-assembly PlanIn.API.dll

# Servisi restart et
sudo systemctl restart planin-api.service
```

---

### ✅ OPTION B: Production Server'da Otomatik Migration (ÖNERİLEN - 10 DK)

Jenkins ve production server aynı makine ise bunu kullan:

```bash
#!/bin/bash
set -e

export PATH="$PATH:/home/jenkins/.dotnet/tools"

APP_NAME="planin-api.service"
TARGET_DIR="/home/apps/planin-api"

echo "==> Servisi durdur"
sudo systemctl stop "${APP_NAME}" || true

echo "==> Jenkins WORKSPACE'e gir"
cd "$WORKSPACE"

echo "==> dotnet restore"
dotnet restore

echo "==> Solution build"
dotnet build PlanInAPI.sln -c Release

echo "==> Publish"
sudo dotnet publish ./PlanInAPI/PlanIn.API.csproj \
  -c Release \
  -r linux-x64 \
  --self-contained false \
  -o "$TARGET_DIR"

echo "==> Migration'ı production'da çalıştır"
cd "$TARGET_DIR"
export ConnectionStrings__DefaultConnection="Server=localhost;Database=PlanInDb;User Id=planin_app;Password=Pk9mL2xT5vR8nQ4wZ3cH;TrustServerCertificate=True;"

dotnet ef database update \
  --assembly PlanIn.DataAccess.dll \
  --startup-assembly PlanIn.API.dll \
  --verbose

echo "==> Servisi başlat"
sudo systemctl start "${APP_NAME}"

echo "==> Deploy tamam."
```

**Avantajları:**
- ✅ Localhost connection kullanır (firewall problemi yok)
- ✅ Otomatik migration
- ✅ Güvenli

---

### ✅ OPTION A: SQL Server Firewall Aç (30 DK+)

**1. Jenkins server IP'sini öğren:**
```bash
curl ifconfig.me
```

**2. SQL Server'da firewall rule ekle**

**Windows SQL Server:**
```powershell
New-NetFirewallRule -DisplayName "Allow Jenkins" -Direction Inbound -Protocol TCP -LocalPort 1433 -Action Allow
```

**Linux/Cloud SQL:**
```bash
# Azure
az sql server firewall-rule create \
  --name AllowJenkins \
  --start-ip-address JENKINS_IP \
  --end-ip-address JENKINS_IP

# AWS RDS - Security Group'u düzenle
```

**3. Test et:**
```bash
# Jenkins server'da
telnet 46.31.148.105 1433
```

**4. Jenkins script'i aynı bırak** (firewall açıksa zaten çalışacak)

---

## Hızlı Karar Tablosu

| Seçenek | Süre | Zorluk | Güvenlik | Önerim |
|---------|------|--------|----------|--------|
| **C: Skip Migration** | 5 dk | ⭐ Kolay | ⭐⭐⭐ | 🚀 ŞİMDİ |
| **B: Production** | 10 dk | ⭐⭐ Orta | ⭐⭐⭐ | 🎯 EN İYİ |
| **A: Firewall** | 30+ dk | ⭐⭐⭐ Zor | ⭐⭐ | ⏰ SONRA |

---

## Hangi Durumda Hangisi?

### Jenkins ve Production AYNI makinede ise:
→ **OPTION B** kullan

### Jenkins ve Production FARKLI makinede ise:
→ **OPTION C** kullan (manuel migration)

### SQL Server yöneticisi varsa:
→ **OPTION A** için ticket aç, şimdilik **OPTION C** kullan

---

## Test Komutları

### SQL Server Erişim Testi
```bash
# Jenkins server'da
telnet 46.31.148.105 1433

# Başarılı ise:
# Connected to 46.31.148.105
# Escape character is '^]'.

# Başarısız ise:
# telnet: Unable to connect to remote host: Connection refused
```

### Migration Test (Production Server'da)
```bash
cd /home/apps/planin-api
export ConnectionStrings__DefaultConnection="Server=localhost;Database=PlanInDb;User Id=planin_app;Password=YOUR_PASSWORD;TrustServerCertificate=True;"

# Pending migrations kontrolü
dotnet ef migrations list \
  --assembly PlanIn.DataAccess.dll \
  --startup-assembly PlanIn.API.dll

# Migration uygula
dotnet ef database update \
  --assembly PlanIn.DataAccess.dll \
  --startup-assembly PlanIn.API.dll
```

---

## Sonraki Adımlar

1. ✅ **ŞİMDİ:** Option C ile deployment'ı çalıştır
2. ⏰ **BU HAFTA:** Option B'ye geçiş yap (otomatik migration)
3. 📅 **GELECEK:** Option A için SQL Server firewall düzenleme

---

**Yardım:** Herhangi bir sorun olursa DEPLOYMENT.md dosyasındaki troubleshooting bölümüne bak.
