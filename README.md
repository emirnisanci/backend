# PlanIn.BackEnd

Social event planning platform backend API built with .NET 8.

## 🏗️ Architecture

```
PlanIn.BackEnd/
├── PlanInAPI/              # Web API Layer (Controllers, Middleware)
├── PlanIn.Business/        # Business Logic Layer (Services)
├── PlanIn.DataAccess/      # Data Access Layer (EF Core, Repositories)
├── PlanInEntities/         # Domain Models & DTOs
└── PlanIn.Core/            # Shared Components (Helpers, Hubs)
```

## 🚀 Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (local or remote)
- Redis (for caching)
- AWS S3 (for file uploads)

### Local Development Setup

1. **Clone the repository**
```bash
git clone https://github.com/PlanInSocial/PlanIn.BackEnd.git
cd PlanIn.BackEnd
```

2. **Configure appsettings.json**
```bash
cd PlanInAPI
cp appsettings.json appsettings.Development.json
# Edit appsettings.Development.json with your local configuration
```

3. **Update connection string**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PlanInDb;Integrated Security=true;TrustServerCertificate=True;"
  }
}
```

4. **Apply migrations**
```bash
dotnet ef database update --project PlanIn.DataAccess --startup-project PlanInAPI
```

5. **Run the application**
```bash
cd PlanInAPI
dotnet run
```

API will be available at `https://localhost:5001` and Swagger at `https://localhost:5001/swagger`

## 🔧 Jenkins Deployment

### Environment Variables

Set these environment variables in Jenkins for production deployment:

```bash
# Database
export ConnectionStrings__DefaultConnection="Server=YOUR_SERVER;Database=PlanInDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"

# Or set ASPNETCORE_ENVIRONMENT to use appsettings.Production.json
export ASPNETCORE_ENVIRONMENT="Production"
```

### Migration Command

```bash
# With environment variable
export ConnectionStrings__DefaultConnection="YOUR_CONNECTION_STRING"
dotnet ef database update --project PlanIn.DataAccess --startup-project PlanInAPI

# With specific environment
ASPNETCORE_ENVIRONMENT=Production dotnet ef database update --project PlanIn.DataAccess --startup-project PlanInAPI
```

### Jenkins Pipeline Script Example

```groovy
stage('Apply Migrations') {
    steps {
        script {
            withEnv(["ASPNETCORE_ENVIRONMENT=Production"]) {
                sh 'dotnet ef database update --project PlanIn.DataAccess --startup-project PlanInAPI'
            }
        }
    }
}
```

## 📦 Features

- ✅ JWT Authentication
- ✅ Role-based Authorization (Admin/User)
- ✅ SignalR Real-time Chat & Notifications
- ✅ Redis Caching
- ✅ AWS S3 File Upload
- ✅ Email Notifications (Mailjet)
- ✅ Push Notifications (Expo)
- ✅ Event Management with Reviews
- ✅ User Following System
- ✅ Geolocation-based Event Search

## 🔐 Security Notes

⚠️ **IMPORTANT**: Never commit sensitive information to Git!

- Use environment variables for production
- Keep `appsettings.Production.json` out of version control
- Rotate API keys and passwords regularly

## 📚 API Documentation

Once running, access Swagger documentation at:
- Local: `https://localhost:5001/swagger`
- Production: `https://your-domain.com/swagger`

## 🧪 Testing

```bash
# Run unit tests (when available)
dotnet test
```

## 📝 License

Proprietary - All rights reserved

## 👥 Team

PlanIn Social - [https://github.com/PlanInSocial](https://github.com/PlanInSocial)
