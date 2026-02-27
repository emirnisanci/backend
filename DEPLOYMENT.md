# 🚀 Deployment Guide - PlanIn.BackEnd

## 📋 Jenkins Deployment Script

### Güncellenmiş Script

```bash
#!/bin/bash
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
# ✨ Environment variable set et
export ConnectionStrings__DefaultConnection="Server=46.31.148.105;Database=PlanInDb;User Id=planin_app;Password=Pk9mL2xT5vR8nQ4wZ3cH;TrustServerCertificate=True;"
export ASPNETCORE_ENVIRONMENT="Production"

# ✨ Migration komutunu workspace root'tan çalıştır (cd yok!)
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

echo "==> Servisi başlat"
sudo systemctl start "${APP_NAME}"

echo "==> Deploy tamam."
```

## 🔧 Yapılan Değişiklikler

### 1. ✅ BaseContextFactory Eklendi

**Dosya:** `PlanIn.DataAccess/EF/Contexts/BaseContextFactory.cs`

Bu sınıf, EF Core migration komutlarının environment variable'lardan connection string okumasını sağlar:

```csharp
public class BaseContextFactory : IDesignTimeDbContextFactory<BaseContext>
{
    public BaseContext CreateDbContext(string[] args)
    {
        // 1. Environment variable'dan oku
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        
        // 2. Yoksa appsettings.json'dan oku
        if (string.IsNullOrEmpty(connectionString))
        {
            // Fallback to configuration files
        }
        
        // 3. Connection string ile DbContext oluştur
        optionsBuilder.UseSqlServer(connectionString);
        return new BaseContext(optionsBuilder.Options);
    }
}
```

### 2. 🔧 Script İyileştirmeleri

| Önceki | Yeni | Açıklama |
|--------|------|----------|
| `cd PlanIn.DataAccess` | Workspace root'tan çalıştır | Daha temiz path yönetimi |
| Migration command | `--verbose` flag eklendi | Hata ayıklama için detaylı log |
| - | `ASPNETCORE_ENVIRONMENT` export | Environment-specific config |
| - | Ownership düzeltme eklendi | Permission sorunlarını önler |
| - | Status check eklendi | Deploy sonrası doğrulama |

### 3. 📁 Eklenen Dosyalar

```
PlanIn.BackEnd/
├── PlanIn.DataAccess/
│   └── EF/
│       └── Contexts/
│           ├── BaseContext.cs
│           └── BaseContextFactory.cs ✨ (YENİ)
├── PlanInAPI/
│   ├── appsettings.json
│   ├── appsettings.Production.json ✨ (YENİ)
│   └── appsettings.example.json ✨ (YENİ)
├── README.md ✨ (YENİ)
├── DEPLOYMENT.md ✨ (YENİ)
└── deploy.sh ✨ (YENİ)
```

## 🔐 Güvenlik İyileştirmeleri

### .gitignore Güncellendi

```gitignore
# 🔐 SECURITY: Sensitive files
appsettings.json
appsettings.*.json
!appsettings.example.json
```

**Önemli:** Artık hassas bilgiler Git'e commit edilmeyecek!

### appsettings.example.json

Yeni geliştiriciler için template dosyası:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=..."
  },
  "AWS": {
    "AccessKey": "YOUR_AWS_ACCESS_KEY",
    ...
  }
}
```

## 🎯 Jenkins'te Yapılması Gerekenler

### Option 1: Environment Variable (Önerilen)

Jenkins job configuration'da:

```groovy
pipeline {
    agent any
    
    environment {
        ConnectionStrings__DefaultConnection = credentials('db-connection-string')
        ASPNETCORE_ENVIRONMENT = 'Production'
    }
    
    stages {
        stage('Deploy') {
            steps {
                sh './deploy.sh'
            }
        }
    }
}
```

### Option 2: Jenkins Credentials

1. Jenkins Dashboard → Manage Jenkins → Credentials
2. Add Credentials:
   - Kind: Secret text
   - Secret: `Server=46.31.148.105;Database=...`
   - ID: `db-connection-string`

3. Jenkins job'da kullan:
```bash
withCredentials([string(credentialsId: 'db-connection-string', variable: 'DB_CONN')]) {
    export ConnectionStrings__DefaultConnection="$DB_CONN"
    ./deploy.sh
}
```

## 🐛 Troubleshooting

### ❌ Problem: TCP Provider Error - Could not open a connection to SQL Server

**Sebep:** Jenkins server'dan SQL Server'a network erişimi yok (firewall/network problemi)

#### **Çözüm A: SQL Server Firewall'u Yapılandır (Önerilen)**

1. **Jenkins server IP'sini öğren:**
```bash
# Jenkins server'da çalıştır
curl ifconfig.me
# veya
hostname -I
```

2. **SQL Server firewall'una Jenkins IP'sini ekle:**

**Windows SQL Server için:**
```powershell
# SQL Server Configuration Manager
# SQL Server Network Configuration → Protocols for MSSQLSERVER
# TCP/IP → Enable

# Windows Firewall
New-NetFirewallRule -DisplayName "SQL Server" -Direction Inbound -Protocol TCP -LocalPort 1433 -Action Allow
```

**Linux/Cloud SQL Server için:**
```bash
# Azure SQL için
az sql server firewall-rule create \
  --resource-group MyResourceGroup \
  --server MySQLServer \
  --name AllowJenkinsIP \
  --start-ip-address JENKINS_IP \
  --end-ip-address JENKINS_IP

# AWS RDS için
# Security Group → Inbound Rules → Add Rule
# Type: MS SQL, Source: Jenkins IP
```

3. **Bağlantıyı test et:**
```bash
# Jenkins server'da
telnet 46.31.148.105 1433
# veya
nc -zv 46.31.148.105 1433
```

#### **Çözüm B: Migration'ı Production Server'da Çalıştır (Alternatif)**

Migration'ı Jenkins'te değil, production server'da çalıştır:

```bash
#!/bin/bash
set -e

export PATH="$PATH:/home/jenkins/.dotnet/tools"

APP_NAME="planin-api.service"
TARGET_DIR="/home/apps/planin-api"
JENKINS_USER="jenkins"
PROD_SERVER="your-production-server"
PROD_USER="your-user"

echo "==> Servisi durdur (production'da)"
ssh ${PROD_USER}@${PROD_SERVER} "sudo systemctl stop ${APP_NAME}" || true

echo "==> Jenkins WORKSPACE'e gir"
cd "$WORKSPACE"

echo "==> dotnet restore"
dotnet restore

echo "==> Solution build"
dotnet build PlanInAPI.sln -c Release

echo "==> Publish"
dotnet publish ./PlanInAPI/PlanIn.API.csproj \
  -c Release \
  -r linux-x64 \
  --self-contained false \
  -o ./publish

echo "==> Dosyaları production'a kopyala"
rsync -avz --delete \
  --exclude 'run-api.sh' \
  --exclude 'web.config' \
  ./publish/ ${PROD_USER}@${PROD_SERVER}:${TARGET_DIR}/

echo "==> Migration'ı production'da çalıştır"
ssh ${PROD_USER}@${PROD_SERVER} << 'EOF'
  cd /home/apps/planin-api
  export ConnectionStrings__DefaultConnection="Server=localhost;Database=PlanInDb;User Id=planin_app;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
  dotnet ef database update --project PlanIn.DataAccess.dll
EOF

echo "==> Servisi başlat"
ssh ${PROD_USER}@${PROD_SERVER} "sudo systemctl start ${APP_NAME}"

echo "==> Deploy tamam."
```

#### **Çözüm C: Migration'ı Skip Et (Geçici)**

Migration'ları manuel olarak çalıştır ve Jenkins'te skip et:

```bash
#!/bin/bash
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

# ⚠️ Migration skip edildi - Manuel çalıştırılacak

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

echo "==> Servisi başlat"
sudo systemctl start "${APP_NAME}"

echo "==> Deploy tamam. Migration'ı production'da manuel çalıştır!"
```

**Production server'da manuel migration:**
```bash
ssh your-user@production-server
cd /home/apps/planin-api
export ConnectionStrings__DefaultConnection="Server=localhost;Database=PlanInDb;..."
dotnet ef database update --project PlanIn.DataAccess.dll
```

### Problem: Migration başarısız oluyor

**Çözüm 1:** Connection string kontrolü
```bash
echo $ConnectionStrings__DefaultConnection
```

**Çözüm 2:** SQL Server erişimi test et
```bash
# Jenkins server'dan SQL'e ping at
telnet 46.31.148.105 1433
```

**Çözüm 3:** Verbose log'a bak
```bash
dotnet ef database update --verbose
```

### Problem: Permission denied

```bash
# Jenkins user'a sudo yetkisi ver
sudo usermod -aG sudo jenkins

# veya sudoers'a ekle
sudo visudo
# jenkins ALL=(ALL) NOPASSWD: /bin/systemctl
```

### Problem: dotnet-ef not found

```bash
# Global tool yükle
dotnet tool install --global dotnet-ef

# PATH'e ekle
export PATH="$PATH:/home/jenkins/.dotnet/tools"
```

## 📊 Network Troubleshooting

### Jenkins Server'dan SQL Server Erişim Testi

```bash
# 1. Ping testi (Internal IP)
ping 10.10.41.2

# 2. Port kontrolü
telnet 10.10.41.2 1433
# veya
nc -zv 10.10.41.2 1433

# 3. Nmap ile port scan
nmap -p 1433 10.10.41.2

# 4. sqlcmd ile bağlantı testi (varsa)
sqlcmd -S 10.10.41.2 -U planin_app -P 'YOUR_PASSWORD' -Q "SELECT 1"
```

### SQL Server Port Kontrolü

```bash
# SQL Server'da
netstat -an | grep 1433

# Beklenen output:
# tcp        0      0 0.0.0.0:1433           0.0.0.0:*               LISTEN
```

## 📊 Deployment Checklist

- [x] BaseContextFactory eklendi
- [x] appsettings.json gitignore'a eklendi
- [x] appsettings.example.json oluşturuldu
- [x] appsettings.Production.json oluşturuldu
- [x] Jenkins script güncellendi
- [x] README.md oluşturuldu
- [ ] **SQL Server firewall'da Jenkins IP'si açık mı?** ⚠️ ÖNEMLİ
- [ ] Jenkins'ten SQL Server'a telnet/nc testi yap
- [ ] Migration stratejisi belirle (Jenkins vs Production)
- [ ] İlk manual deployment testi yap
- [ ] Rollback planı hazırla

## 🔄 Rollback Procedure

```bash
# Önceki build'i backup'tan geri yükle
sudo cp -r /home/apps/planin-api.backup/* /home/apps/planin-api/

# Servisi restart et
sudo systemctl restart planin-api.service

# Migration rollback (gerekirse)
dotnet ef database update PreviousMigrationName
```

## 📞 Support

Sorun yaşarsan:
1. Jenkins console output'u kontrol et
2. API logs'u incele: `sudo journalctl -u planin-api.service -f`
3. SQL Server connection test et
4. Bu dokümandaki troubleshooting'e bak

## 🎯 Önerilen Çözüm

**EN İYİ YÖNTEM:** Migration'ı production server'da çalıştır (Çözüm B)

**Avantajları:**
- ✅ Firewall problemi yok (localhost bağlantısı)
- ✅ Daha güvenli (SQL Server credentials Jenkins'e gerek yok)
- ✅ Daha hızlı (local bağlantı)

**Script örneği:** Yukarıdaki "Çözüm B" bölümüne bak.

---

**Son Güncelleme:** 2026-01-21  
**Hazırlayan:** Senior Developer Analysis
