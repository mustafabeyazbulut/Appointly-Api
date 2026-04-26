# Changelog

Bu projede yapilan tum dikkate deger degisiklikler bu dosyada belgelenir.

Format [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) standardina uyar
ve bu proje [Semantic Versioning](https://semver.org/spec/v2.0.0.html) kullanir.

## [Unreleased]

### Added
- Ilk surum hazirligi.

### Changed

### Deprecated

### Removed

### Fixed

### Security

## [0.1.0] - 2026-04-26

### Added
- Çok kiracılı (multi-tenant) çözüm iskeleti: Domain, Application, Infrastructure, API ve Shared katmanları.
- PostgreSQL üzerinde EF Core ile kalıcılık ve subdomain bazlı kiracı çözümleme middleware'i.
- ASP.NET Core Identity + JWT (access/refresh token) tabanlı kimlik doğrulama.
- SuperAdmin / TenantAdmin / Staff rolleri ve seed verisi (varsayılan planlar, SMS paketleri, SuperAdmin kullanıcı).
- Plan ve SMS paketleri için public listeleme ile SuperAdmin yönetim uçları.

[Unreleased]: https://github.com/mustafabeyazbulut/Appointly-Api/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/mustafabeyazbulut/Appointly-Api/releases/tag/v0.1.0
