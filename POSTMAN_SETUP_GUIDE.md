# DriveMate API - Postman Testing Guide

## 📋 Prerequisites

- .NET 8 SDK installed
- SQL Server installed and running locally
- Postman installed
- Visual Studio Code (or any IDE)

---

## 🗄️ Database Setup

### 1. Verify Database Connection

The connection string is already configured in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=DriveMateDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

**If your SQL Server uses different credentials**, update the connection string accordingly.

### 2. Apply Migrations

The database migrations are already created. To apply them:

```bash
cd C:\Users\HP\Desktop\DriveMate
dotnet ef database update --project DriveMate.Persistence\DriveMate.Persistence.csproj --startup-project DriveMate.Api\DriveMate.Api.csproj
```

This will create the `DriveMateDb` database with all tables.

---

## 🚀 Running the API

### Step 1: Navigate to Project Directory

```bash
cd C:\Users\HP\Desktop\DriveMate
```

### Step 2: Build the Solution

```bash
dotnet build
```

### Step 3: Run the API

```bash
dotnet run --project DriveMate.Api\DriveMate.Api.csproj
```

The API will start and be available at:
- **HTTPS**: `https://localhost:5001`
- **HTTP**: `http://localhost:5000`

**Note**: The database will be automatically seeded with default users on first run.

---

## 📖 Accessing Swagger

Once the API is running:

1. Open your browser
2. Navigate to: **`https://localhost:5001`** (or `http://localhost:5000`)
3. Swagger UI will be displayed at the root

### Using Swagger with JWT Authentication

1. Click the **"Authorize"** button at the top of Swagger UI
2. In the "Value" field, enter: `Bearer YOUR_ACCESS_TOKEN`
3. Click **"Authorize"** and then **"Close"**
4. Now you can test protected endpoints directly from Swagger

---

## 📦 Postman Collection Setup

### Step 1: Import Collection

1. Open **Postman**
2. Click **"Import"** button (top left)
3. Select **"File"** tab
4. Browse and select: `DriveMate_Postman_Collection.json`
5. Click **"Import"**

### Step 2: Import Environment

1. In Postman, click **"Import"** again
2. Select **"File"** tab
3. Browse and select: `DriveMate_Postman_Environment.json`
4. Click **"Import"**

### Step 3: Select Environment

1. In the top-right corner of Postman, click the environment dropdown
2. Select **"DriveMate Local"**
3. Verify the `baseUrl` is set to: `https://localhost:5001`

**Note**: If your API runs on a different port, update the `baseUrl` in the environment.

---

## 🔐 Default User Credentials

The database is seeded with the following users:

| Role | Email | Password |
|------|-------|----------|
| **SuperAdmin** | `superadmin@drivemate.local` | `SuperAdmin@123` |
| **ContentAdmin** | `contentadmin@drivemate.local` | `ContentAdmin@123` |
| **AnalyticsAdmin** | `analyticsadmin@drivemate.local` | `AnalyticsAdmin@123` |
| **User** | `user@drivemate.local` | `User@123` |

---

## ✅ Testing Endpoints - Correct Order

### Phase 1: Authentication

1. **Login** (`POST /api/auth/login`)
   - Use: `user@drivemate.local` / `User@123`
   - **Important**: The token will be automatically saved to the environment variable
   - Check the response - you should see `accessToken` and `refreshToken`

2. **Get Profile** (`GET /api/user/profile`)
   - This endpoint requires authentication
   - The Bearer token is automatically included from the login response

### Phase 2: User Features

3. **Add Vehicle** (`POST /api/vehicles`)
   - You'll need valid `brandId` and `modelId` (create via Admin Catalog Import first, or use IDs from seeded data)

4. **Get My Vehicles** (`GET /api/vehicles/my`)

5. **Search Service Centers** (`GET /api/servicecenters/search`)
   - Use coordinates: `latitude=40.7128&longitude=-74.0060`

6. **Get Service Center Details** (`GET /api/servicecenters/{id}`)
   - Replace `{id}` with an actual service center ID

7. **Create Booking** (`POST /api/bookings`)
   - Use a valid `serviceCenterId` from the search results

8. **Get My Bookings** (`GET /api/bookings/my`)

### Phase 3: AI Features

9. **AI Chatbot** (`POST /api/chatbot/message`)
   - Send any message to test the chatbot

10. **AI Sound Diagnosis** (`POST /api/diagnostics/analyze`)
    - **Important**: Add header `X-Device-Hash: device-hash-example-12345`
    - Upload an audio file (WAV, MP3, etc.)
    - Free users are limited to 5 scans per device per day

11. **Get Diagnosis History** (`GET /api/diagnostics/history`)

### Phase 4: Community

12. **Create Post** (`POST /api/community`)
    - Use form-data with `title`, `content`, and optionally `images`

13. **Get Posts** (`GET /api/community`)

### Phase 5: Admin Endpoints

**Switch to Admin Account**:
- Use **Login** endpoint with admin credentials (e.g., `superadmin@drivemate.local` / `SuperAdmin@123`)

14. **Admin - Import Catalog** (`POST /api/admin/catalog/import`)
    - Requires: `SuperAdmin` or `ContentAdmin` role
    - Import car brands/models/specs

15. **Admin - Analytics** (All require `SuperAdmin` or `AnalyticsAdmin`):
    - `GET /api/admin/analytics/top-cars`
    - `GET /api/admin/analytics/top-parts`
    - `GET /api/admin/analytics/top-service-centers`
    - `GET /api/admin/analytics/audio-stats`

16. **Admin - Users** (Requires `SuperAdmin`):
    - `GET /api/admin/users`
    - `POST /api/admin/users/{id}/toggle-active`

17. **Admin - Community Moderation** (Requires `SuperAdmin` or `ContentAdmin`):
    - `POST /api/community/{id}/flag`
    - `DELETE /api/community/{id}`

---

## 🔧 Troubleshooting

### API Won't Start

1. **Check SQL Server is running**
   ```bash
   # Windows: Check SQL Server service in Services
   ```

2. **Verify connection string** in `appsettings.json`

3. **Check port conflicts**
   - Default ports: 5000 (HTTP), 5001 (HTTPS)
   - If ports are in use, update `launchSettings.json` or use:
     ```bash
     dotnet run --project DriveMate.Api\DriveMate.Api.csproj --urls "http://localhost:5002"
     ```

### Database Migration Errors

If migrations fail:
```bash
# Remove existing migration (if needed)
dotnet ef migrations remove --project DriveMate.Persistence\DriveMate.Persistence.csproj --startup-project DriveMate.Api\DriveMate.Api.csproj

# Create fresh migration
dotnet ef migrations add InitialCreate --project DriveMate.Persistence\DriveMate.Persistence.csproj --startup-project DriveMate.Api\DriveMate.Api.csproj

# Apply migration
dotnet ef database update --project DriveMate.Persistence\DriveMate.Persistence.csproj --startup-project DriveMate.Api\DriveMate.Api.csproj
```

### Postman Token Not Working

1. **Verify token is saved**: Check environment variable `token` in Postman
2. **Check token format**: Should be `Bearer {token}` (Postman adds "Bearer" automatically)
3. **Token expired**: Login again to get a new token
4. **Wrong user role**: Some endpoints require specific roles (SuperAdmin, ContentAdmin, AnalyticsAdmin)

### SSL Certificate Errors

If you get SSL errors in Postman:
1. Go to **Settings** → **General**
2. Turn **OFF** "SSL certificate verification" (for local testing only)

---

## 📝 Notes

- **Device Hash**: For AI Sound Diagnosis, include the `X-Device-Hash` header. This is used to track daily limits per device.
- **Pagination**: Most list endpoints support `pageNumber` and `pageSize` query parameters.
- **File Uploads**: Community posts and audio diagnosis support file uploads via form-data.
- **Auto Token**: The Postman collection automatically extracts and saves tokens from login/register responses.

---

## 🎯 Quick Test Checklist

- [ ] API starts without errors
- [ ] Swagger UI accessible at root URL
- [ ] Database seeded with default users
- [ ] Postman collection imported
- [ ] Postman environment imported and selected
- [ ] Login endpoint works and saves token
- [ ] Protected endpoint (Get Profile) works with token
- [ ] Admin endpoints work with admin credentials

---

## 📞 Support

If you encounter issues:
1. Check the console logs for detailed error messages
2. Verify all prerequisites are met
3. Ensure SQL Server is accessible
4. Check that ports 5000/5001 are not in use

---

**Happy Testing! 🚀**


