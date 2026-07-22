# Bayi Portal

Şölen için yurtiçi/yurtdışı bayi sipariş, onay, iade, finans ve marka içerik yönetimi portalı. Mimari kararlar ve kapsam için: `.claude/plans` altındaki onaylı plan dokümanına bakılabilir.

## Monorepo Yapısı

```
backend/   .NET 10 Clean Architecture (Domain/Application/Infrastructure/Integration.Sap/Api)
app/       Flutter (tek kod tabanı: mobil + web)
infra/     docker-compose ile tüm lokal ortam (mssql, redis, seq, minio, sap-mock, sac-mock, mailhog)
```

## Ön Koşullar

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (Compose v2 dahil)
- .NET 10 SDK (backend'i container dışında çalıştırmak/geliştirmek isterseniz)
- Flutter SDK 3.41+ (mobil/web uygulamayı çalıştırmak için)

## Lokal Ortamı Ayağa Kaldırma

```bash
cd infra
cp .env.example .env   # opsiyonel, varsayılan değerler zaten çalışır
docker compose up --build
```

Bu komut şunları ayağa kaldırır:

| Servis | Amaç | Adres |
|---|---|---|
| `api` | Backend REST API | http://localhost:5080 |
| `mssql` | Veritabanı (SQL Server 2022) | localhost:1433 |
| `redis` | Cache | localhost:6379 |
| `seq` | Log görüntüleme arayüzü | http://localhost:8081 |
| `minio` | Medya depolama (S3 uyumlu, MinIO konsolu) | http://localhost:9001 |
| `mailhog` | Lokalde mail yakalama (fake SMTP + web UI) | http://localhost:8025 |
| `sap-mock` | SAP REST API stub (WireMock) | http://localhost:8091 |
| `sac-mock` | SAC (araç doluluk) API stub (WireMock) | http://localhost:8092 |

> Not: `sap-mock` ve `sac-mock`, gerçek SAP/SAC ortamlarına lokal geliştirmede erişim olmadığı için WireMock ile simüle edilir. Yeni endpoint gerektiğinde `infra/mocks/sap/mappings/` veya `infra/mocks/sac/mappings/` altına yeni bir stub JSON dosyası eklemek yeterlidir.

## Backend'i Container Dışında Geliştirme

```bash
cd backend
dotnet build
dotnet test
dotnet run --project src/BayiPortal.Api
```

## Flutter Uygulamasını Çalıştırma

```bash
cd app
flutter pub get
flutter gen-l10n
dart run build_runner build --delete-conflicting-outputs

flutter run -d chrome   # web
flutter run              # bağlı emulator/cihaz — mobil
```

Test:

```bash
flutter analyze
flutter test
```

## Diller

TR (varsayılan), EN, RU, AR (RTL), ES. Çeviri kaynakları: `app/lib/core/i18n/arb/*.arb`. Yeni bir metin eklerken önce `app_tr.arb`'ye anahtar eklenir, sonra diğer dillerde çevrilir, ardından `flutter gen-l10n` çalıştırılır.
