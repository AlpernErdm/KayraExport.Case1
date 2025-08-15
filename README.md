# Product Manager API

Bu proje, ürün yönetimi için geliştirilmiş bir REST API'dir. Clean Architecture prensiplerine uygun olarak tasarlanmış ve .NET 9 ile geliştirilmiştir.

## 🚀 Özellikler

- **RESTful API**: Ürün CRUD işlemleri
- **Clean Architecture**: Katmanlı mimari yapısı
- **Entity Framework Core**: SQL Server veritabanı desteği
- **AutoMapper**: Entity-DTO mapping
- **Swagger/OpenAPI**: API dokümantasyonu
- **Global Exception Handling**: Merkezi hata yönetimi
- **Dependency Injection**: IoC container desteği

## 🏗️ Proje Yapısı

```
ProductAPI/
├── Core/                           # Domain Layer
│   ├── Entities/                  # Domain entities
│   │   └── Product.cs            # Ürün entity'si
│   ├── Interfaces/                # Repository & Service contracts
│   │   ├── IProductRepository.cs # Repository interface
│   │   └── IProductService.cs    # Service interface
│   ├── Models/                    # DTOs
│   │   ├── CreateProductDto.cs   # Ürün oluşturma DTO'su
│   │   └── ProductDto.cs         # Ürün DTO'su
│   └── AutoMapper/               # Mapping profiles
│       └── MappingProfile.cs     # AutoMapper konfigürasyonu
├── Infrastructure/                # Data & External Services
│   ├── Data/                     # Persistence layer
│   │   ├── ApplicationDbContext.cs # EF Core DbContext
│   │   └── Repositories/         # Repository implementations
│   │       └── ProductRepository.cs
│   └── Services/                 # Business logic
│       └── ProductService.cs     # Ürün iş mantığı
├── Controllers/                   # API endpoints
│   └── ProductsController.cs     # Ürün controller'ı
├── Middleware/                    # Custom middleware
│   └── GlobalExceptionHandlerMiddleware.cs # Global exception handling
├── Properties/                    # Launch settings
├── Program.cs                     # Application entry point
└── appsettings.json              # Konfigürasyon dosyası
```

## 📋 Gereksinimler

- **.NET 9.0 SDK** veya üzeri
- **SQL Server** (LocalDB, Express veya Developer Edition)
- **Visual Studio 2022** veya **Visual Studio Code**

## 🛠️ Kurulum

### 1. Projeyi Klonlayın

```bash
git clone <repository-url>
cd Case1/ProductAPI
```

### 2. Veritabanı Bağlantısını Ayarlayın

`appsettings.json` dosyasındaki connection string'i güncelleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=Case1Db;Integrated Security=True;TrustServerCertificate=true;MultipleActiveResultSets=true"
  }
}
```

**LocalDB için:**
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=Case1Db;Trusted_Connection=true;MultipleActiveResultSets=true"
```

**SQL Server Express için:**
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=Case1Db;Integrated Security=True;TrustServerCertificate=true;MultipleActiveResultSets=true"
```

### 3. Veritabanını Oluşturun

```bash
# Package Manager Console (Visual Studio)
Add-Migration InitialCreate
Update-Database

# Veya CLI
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Bağımlılıkları Yükleyin

```bash
dotnet restore
```

## 🚀 Çalıştırma

### Visual Studio ile

1. `ProductAPI` projesini başlatın (F5)
2. Tarayıcı otomatik olarak Swagger UI'ı açacak
3. Veya manuel olarak: `https://localhost:7250/swagger`

### CLI ile

```bash
cd ProductAPI
dotnet run
```

Uygulama şu URL'lerde çalışacak:
- **HTTPS**: `https://localhost:7250`
- **HTTP**: `http://localhost:5231`
- **Swagger UI**: `https://localhost:7250/swagger`

## 📚 API Endpoints

### Ürün İşlemleri

| Method | Endpoint | Açıklama |
|--------|----------|-----------|
| `GET` | `/api/products` | Tüm ürünleri listele |
| `GET` | `/api/products/{id}` | ID ile ürün getir |
| `POST` | `/api/products` | Yeni ürün oluştur |
| `DELETE` | `/api/products/{id}` | Ürün sil |

### Request/Response Örnekleri

#### Ürün Oluşturma
```http
POST /api/products
Content-Type: application/json

{
  "name": "Test Ürün",
  "description": "Test açıklaması",
  "price": 99.99
}
```

#### Başarılı Response
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Test Ürün",
  "description": "Test açıklaması",
  "price": 99.99,
  "createdAt": "2024-01-15T10:30:00Z"
}
```

#### Hata Response (404)
```json
{
  "success": false,
  "message": "Product with ID 3fa85f64-5717-4562-b3fc-2c963f66afa6 not found."
}
```

## 🔧 Konfigürasyon

### Environment Variables

```bash
# Development
ASPNETCORE_ENVIRONMENT=Development

# Production
ASPNETCORE_ENVIRONMENT=Production
```

### Swagger Konfigürasyonu

Swagger UI varsayılan olarak Development ortamında aktif. Production'da devre dışı bırakmak için:

```csharp
// Program.cs
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

## 🧪 Test

### HTTP Dosyası ile Test

Proje kökündeki `ProductAPI.http` dosyasını kullanarak test edebilirsiniz:

```http
### Tüm ürünleri getir
GET https://localhost:7250/api/products

### Ürün oluştur
POST https://localhost:7250/api/products
Content-Type: application/json

{
  "name": "Test Ürün",
  "description": "Test açıklaması",
  "price": 99.99
}

### Ürün getir (ID ile)
GET https://localhost:7250/api/products/{{productId}}

### Ürün sil
DELETE https://localhost:7250/api/products/{{productId}}
```

## 🐛 Hata Ayıklama

### Yaygın Hatalar

1. **Veritabanı Bağlantı Hatası**
   - Connection string'i kontrol edin
   - SQL Server servisinin çalıştığından emin olun

2. **Migration Hatası**
   - `dotnet ef database update` komutunu çalıştırın
   - Veritabanının mevcut olduğundan emin olun

3. **Port Çakışması**
   - `launchSettings.json`'da port numaralarını değiştirin
   - Başka uygulamaların aynı portu kullanmadığından emin olun

### Logs

Uygulama logları console'da görüntülenir. Detaylı loglar için `appsettings.json`'da log level'ı ayarlayın:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## 📦 NuGet Paketleri

| Paket | Versiyon | Açıklama |
|-------|----------|-----------|
| `Microsoft.EntityFrameworkCore` | 9.0.8 | EF Core |
| `Microsoft.EntityFrameworkCore.SqlServer` | 9.0.8 | SQL Server provider |
| `AutoMapper` | 15.0.1 | Object mapping |
| `Swashbuckle.AspNetCore` | 6.6.2 | Swagger/OpenAPI |
| `SendGrid` | 9.29.3 | Email service |

## 🔄 Geliştirme

### Yeni Entity Ekleme

1. `Core/Entities/` altında entity oluşturun
2. `Core/Models/` altında DTO'ları oluşturun
3. `Core/Interfaces/` altında interface'leri tanımlayın
4. `Infrastructure/Data/Repositories/` altında repository implementasyonu yapın
5. `Infrastructure/Services/` altında service implementasyonu yapın
6. `Controllers/` altında controller ekleyin
7. `Program.cs`'de DI kayıtlarını yapın

### Migration Oluşturma

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```