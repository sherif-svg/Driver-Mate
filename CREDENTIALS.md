# DriveMate API - Default Credentials

## 🔐 Seeded User Accounts

The following users are automatically created when the API starts for the first time:

| Role | Email | Password | Access Level |
|------|-------|----------|--------------|
| **SuperAdmin** | `superadmin@drivemate.local` | `SuperAdmin@123` | Full access to all admin endpoints |
| **ContentAdmin** | `contentadmin@drivemate.local` | `ContentAdmin@123` | Catalog management, community moderation |
| **AnalyticsAdmin** | `analyticsadmin@drivemate.local` | `AnalyticsAdmin@123` | Analytics endpoints only |
| **User** | `user@drivemate.local` | `User@123` | Standard user features |

---

## 🌐 API Endpoints

- **Base URL**: `https://localhost:5001` (HTTPS) or `http://localhost:5000` (HTTP)
- **Swagger UI**: `https://localhost:5001` (root URL)

---

## 📦 Database

- **Database Name**: `DriveMateDb`
- **Server**: `localhost`
- **Connection**: Windows Authentication (Trusted Connection)

---

## 🔑 JWT Configuration

- **Issuer**: `DriveMateIssuer`
- **Audience**: `DriveMateAudience`
- **Access Token Lifetime**: 60 minutes
- **Refresh Token Lifetime**: 7 days

---

## 📝 Quick Start

1. **Start API**: `dotnet run --project DriveMate.Api\DriveMate.Api.csproj`
2. **Login**: Use any of the credentials above via `POST /api/auth/login`
3. **Get Token**: Token is automatically saved in Postman environment
4. **Test Endpoints**: Use the imported Postman collection

---

**Note**: Change the JWT key in `appsettings.json` for production use!


