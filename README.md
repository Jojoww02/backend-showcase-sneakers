# Backend Showcase Sneakers API

Backend API untuk mengelola data sneakers menggunakan ASP.NET Core Web API dengan Entity Framework Core dan Swagger/OpenAPI.

## Fitur

- ✅ RESTful API dengan CRUD operations
- ✅ Entity Framework Core dengan SQLite (file-based database)
- ✅ Swagger/OpenAPI untuk dokumentasi API
- ✅ CORS enabled untuk frontend integration
- ✅ Model validation dan error handling

## Teknologi yang Digunakan

- .NET 10.0
- ASP.NET Core Web API
- Entity Framework Core 10.0.1
- SQLite (file-based database, tidak perlu install server terpisah)
- Swagger/OpenAPI

## Prerequisites

- .NET SDK 10.0 atau lebih baru
- Tidak perlu install database server (menggunakan SQLite)

## Instalasi dan Setup

1. **Clone atau download project ini**

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Connection String sudah dikonfigurasi**
   
   Database menggunakan SQLite dengan connection string:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=BackendShowcaseSneakers.db"
   }
   ```
   
   File database akan dibuat otomatis di root project saat pertama kali menjalankan aplikasi.

4. **Build project**
   ```bash
   dotnet build
   ```

5. **Run project**
   ```bash
   dotnet run
   ```

   Aplikasi akan berjalan di:
   - HTTP: `http://localhost:5000`
   - HTTPS: `https://localhost:5001`

6. **Akses Swagger UI**
   
   Buka browser dan akses:
   - Swagger UI: `https://localhost:5001/swagger` atau `http://localhost:5000/swagger`
   - Swagger JSON: `https://localhost:5001/swagger/v1/swagger.json`

## API Endpoints

### GET /api/sneakers
Mendapatkan semua sneakers
- **Response**: Array of sneakers

### GET /api/sneakers/{id}
Mendapatkan sneaker berdasarkan ID
- **Parameters**: `id` (int)
- **Response**: Sneaker object

### POST /api/sneakers
Membuat sneaker baru
- **Body**: 
  ```json
  {
    "name": "Air Max 90",
    "brand": "Nike",
    "description": "Classic running shoes",
    "price": 150.00,
    "size": "42",
    "color": "Black/White",
    "stock": 10,
    "imageUrl": "https://example.com/image.jpg"
  }
  ```
- **Response**: Created sneaker dengan status 201

### PUT /api/sneakers/{id}
Mengupdate sneaker yang sudah ada
- **Parameters**: `id` (int)
- **Body**: Sneaker object dengan data yang diupdate
- **Response**: No content (204)

### DELETE /api/sneakers/{id}
Menghapus sneaker
- **Parameters**: `id` (int)
- **Response**: No content (204)

## Model Sneaker

```csharp
{
  "id": 0,
  "name": "string",
  "brand": "string",
  "description": "string",
  "price": 0.00,
  "size": "string",
  "color": "string",
  "stock": 0,
  "imageUrl": "string",
  "createdAt": "2024-01-01T00:00:00Z",
  "updatedAt": "2024-01-01T00:00:00Z"
}
```

## Database

Database SQLite akan dibuat otomatis saat aplikasi pertama kali dijalankan menggunakan `EnsureCreated()`. File database (`BackendShowcaseSneakers.db`) akan berada di root project.

**Catatan:** SQLite adalah file-based database yang sangat cocok untuk development dan tidak memerlukan instalasi server terpisah.

Untuk menggunakan migrations (recommended untuk production):

1. **Create migration**
   ```bash
   dotnet ef migrations add InitialCreate
   ```

2. **Update database**
   ```bash
   dotnet ef database update
   ```

## Testing API

Anda dapat menggunakan:
- **Swagger UI** (jika tersedia di development mode)
- **Postman**
- **curl**
- **HTTP file** yang sudah disediakan (`BackendShowcaseSneakers.http`)

### Contoh dengan curl:

```bash
# Get all sneakers
curl -X GET https://localhost:5001/api/sneakers

# Create new sneaker
curl -X POST https://localhost:5001/api/sneakers \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Air Max 90",
    "brand": "Nike",
    "description": "Classic running shoes",
    "price": 150.00,
    "size": "42",
    "color": "Black/White",
    "stock": 10,
    "imageUrl": "https://example.com/image.jpg"
  }'
```

## Struktur Project

```
BackendShowcaseSneakers/
├── Controllers/
│   └── SneakersController.cs    # API Controller
├── Data/
│   └── ApplicationDbContext.cs   # Database Context
├── Models/
│   └── Sneaker.cs                # Sneaker Model
├── Properties/
│   └── launchSettings.json       # Launch settings
├── appsettings.json              # Configuration
├── Program.cs                    # Application entry point
└── BackendShowcaseSneakers.csproj
```

## Catatan

- Database akan dibuat otomatis saat pertama kali menjalankan aplikasi
- Pastikan SQL Server LocalDB sudah terinstall
- Untuk production, gunakan migrations dan jangan gunakan `EnsureCreated()`
- CORS sudah dikonfigurasi untuk allow all origins (untuk development)

## License

MIT License

