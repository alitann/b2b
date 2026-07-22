# Backend — BayiPortal (.NET 10)

Şölen Bayi Portal'ın backend'i. Mimari kararların tam gerekçesi için repo kökündeki onaylı plan dokümanına bakılabilir; burası sadece bu klasörde çalışırken geçerli olan somut kurallar içindir.

## Katman Yapısı (Clean Architecture)

```
src/
  BayiPortal.Domain/           bağımlılığı yok — entity/aggregate/enum, iş kuralları burada
  BayiPortal.Application/      MediatR handler'lar (CQRS), FluentValidation, sadece Domain'e bağımlı
  BayiPortal.Infrastructure/   EF Core (MSSQL), ASP.NET Core Identity, Redis, Graph API mail, MinIO/S3
  BayiPortal.Integration.Sap/  SAP REST/RFC anti-corruption layer, outbox worker, Polly retry
  BayiPortal.Api/              controllers, DI wiring (Program.cs), appsettings
tests/
  BayiPortal.Domain.Tests/         xUnit + FluentAssertions
  BayiPortal.Application.Tests/    xUnit + FluentAssertions + NSubstitute
  BayiPortal.Api.IntegrationTests/ WebApplicationFactory + Testcontainers.MsSql
```

Bağımlılık yönü tek yönlü: `Api` → (`Application`, `Infrastructure`, `Integration.Sap`) → `Domain`. Infrastructure/Integration.Sap birbirine referans vermez; ortak ihtiyaçlar `Application/Common/Interfaces` altında arayüz olarak tanımlanır, implementasyon Infrastructure/Integration.Sap'te yapılır.

## Domain Modeli — Bilinmesi Gerekenler

- **`Bayi`** (`src/BayiPortal.Domain/Dealers/Bayi.cs`): SAP müşteri kaydının karşılığı, `OrderChannel` (Domestic/International) taşır.
- **`DealerUser`** (`src/BayiPortal.Domain/Identity/DealerUser.cs`): Bayi tarafının **kendi** yetkilendirme hiyerarşisi — `BayiKullanicisi → Şef → Müdür → Direktör`. Sadece `BayiKullanicisi` rolü doğrudan `Bayi` ile yetkilendirilebilir (`AuthorizeBayi`); üst roller `SupervisorUserId` zinciri üzerinden **transitif/union** olarak devralır. Bu hesaplama MSSQL recursive CTE ile yapılacak, arayüzü `Application/Common/Interfaces/IDealerAuthorizationScopeService.cs`'de tanımlı — implementasyon henüz yazılmadı.
- **`EmployeeUser`** (`src/BayiPortal.Domain/Identity/EmployeeUser.cs`): Şölen çalışanı, `ApprovalChannel` (Domestic/International) ile onay hiyerarşisi ayrışır. **`DealerUser` hiyerarşisiyle karıştırılmamalı** — bunlar iki ayrı, birbirinden bağımsız yetkilendirme modelidir.
- Kimlik doğrulama: kendi yazdığımız **ASP.NET Core Identity** (Keycloak/Azure AD B2C değil). Herkes (çalışan + bayi) bu portale özel hesap/şifre kullanır. Bayi (dış) kullanıcılarda **TOTP MFA zorunlu** (`Otp.NET` paketi eklendi), iç kullanıcılarda MFA yok.
- Sipariş modeli henüz yazılmadı; plana göre `DomesticOrder`/`InternationalOrder` ayrımı ve `IntegrationStatus` (Pending/Retrying/Sent/Failed) alanı ile outbox pattern kurulacak.

## Konvansiyonlar

- **DDD + TDD**: Yeni bir iş kuralı önce Domain'de bir test ile ifade edilir (bkz. `tests/BayiPortal.Domain.Tests/DealerUserTests.cs` örnek pattern), sonra implemente edilir.
- **CQRS/MediatR**: Her use case `Application/<Feature>/Commands|Queries` altında bir `IRequest`/`IRequestHandler` çifti. DI kaydı `DependencyInjection.cs`'deki `AddMediatR` assembly taramasıyla otomatik.
- Yeni bir dış servis entegrasyonu (mail, medya, SAP/SAC) her zaman önce `Application/Common/Interfaces` altında bir arayüz olarak tanımlanır, Infrastructure/Integration.Sap'te implemente edilir — asla doğrudan Api veya Application katmanından somut SDK çağrısı yapılmaz.
- appsettings.json'daki `mssql`/`redis`/`sap-mock`/`sac-mock` host adları **docker-compose servis isimleridir**; container dışında (host'ta `dotnet run`) çalıştırırken bunları `localhost` ve ilgili portlarla override etmek gerekir (bkz. `infra/CLAUDE.md`).

## Komutlar

```bash
dotnet build                                    # tüm solution
dotnet test                                     # tüm testler
dotnet test tests/BayiPortal.Domain.Tests       # tek proje
dotnet run --project src/BayiPortal.Api         # container dışında çalıştır
```

## Bilinen Tuzaklar

- **`.dockerignore` (`backend/.dockerignore`) asla silinmemeli.** Host'ta `dotnet build`/`dotnet test` çalıştırdıktan sonra oluşan `bin/`/`obj/` klasörleri, `.dockerignore` yoksa Docker build context'ine kopyalanıp container'ın restore çıktısını host'un (macOS/ARM) NuGet paket yollarıyla eziyor — `dotnet publish` sırasında "Package X was not found" hatası verir. Bunu bir kez yaşadık, kökü bu.
- `Microsoft.OpenApi` paketi `Api.csproj`'de **explicit olarak 2.11.0'a pinlenmiş** — `Microsoft.AspNetCore.OpenApi`'nin transitive getirdiği 2.0.0 sürümünde bilinen bir güvenlik açığı var (GHSA-v5pm-xwqc-g5wc), ama 3.x'e geçmek source generator'ları kırıyor (`IOpenApiMediaType.Example` read-only hatası). 2.x serisinde kalıp en son patch'e sabitlemek doğru çözüm.
