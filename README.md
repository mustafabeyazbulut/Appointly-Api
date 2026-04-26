# Appointly API

> Çok kiracılı (multi-tenant) randevu ve salon yönetimi platformunun .NET 10 tabanlı backend API'si.

## Genel Bakış

Appointly API; her kiracıya ayrı PostgreSQL şeması veren, JWT tabanlı kimlik doğrulama, abonelik planları ve SMS kredi paketleri yönetimi sunan bir SaaS backend uygulamasıdır. Kiracılar subdomain üzerinden çözümlenir; SuperAdmin platformu, TenantAdmin ise kendi kiracısını yönetir.

Çözüm Clean Architecture katmanları ile düzenlenmiştir: `Appointly.Domain`, `Appointly.Application`, `Appointly.Infrastructure`, `Appointly.API` ve ortak `Appointly.Shared`.

## Gereksinimler

- .NET 10 SDK
- PostgreSQL 14+
- `dotnet-ef` aracı (migration için): `dotnet tool install --global dotnet-ef`

## Kurulum

```bash
git clone https://github.com/mustafabeyazbulut/Appointly-Api.git
cd Appointly-Api
dotnet restore
```

`Appointly.API/appsettings.json` dosyasındaki bağlantı dizesini ve JWT imzalama anahtarını kendi ortamınıza göre güncelleyin (production değerleri için user secrets / environment variables kullanın).

## Kullanim

```bash
dotnet run --project Appointly.API
```

Uygulama çalıştığında:

- HTTP: <http://localhost:5151>
- HTTPS: <https://localhost:7209>
- Swagger UI (Development): <https://localhost:7209/swagger>

İlk çalıştırmada migration'lar otomatik uygulanır ve seed verisi (roller, varsayılan planlar, SMS paketleri, SuperAdmin kullanıcı) yüklenir.

## Yapilandirma

`appsettings.json` üzerinden okunan başlıca ayarlar:

| Bölüm / Anahtar | Açıklama | Varsayılan |
|-----------------|----------|------------|
| `ConnectionStrings:Postgres` | PostgreSQL bağlantı dizesi | `Host=localhost;Port=5432;Database=appointly;...` |
| `Jwt:SigningKey` | JWT imzalama anahtarı (en az 32 karakter, gizli) | *gerçek değerle değiştirilmeli* |
| `Jwt:Issuer` | Token issuer | `Appointly` |
| `Jwt:Audience` | Token audience | `AppointlyClients` |
| `Jwt:AccessTokenMinutes` | Access token ömrü (dk) | `60` |
| `Jwt:RefreshTokenDays` | Refresh token ömrü (gün) | `7` |
| `SuperAdmin:Email` | Seed edilen platform yöneticisinin e-postası | `superadmin@appointly.local` |
| `SuperAdmin:Password` | Seed edilen platform yöneticisinin şifresi | *gerçek değerle değiştirilmeli* |

## Gelistirme

```bash
dotnet build
dotnet test

# Yeni migration eklemek
dotnet ef migrations add <MigrationAdi> \
    --project Appointly.Infrastructure \
    --startup-project Appointly.API

# Veritabanını güncellemek
dotnet ef database update \
    --project Appointly.Infrastructure \
    --startup-project Appointly.API
```

## Lisans

Bu proje [Apache License 2.0](LICENSE) ile lisanslanmistir.
