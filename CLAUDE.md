# Bayi Portal — Monorepo

Şölen için yurtiçi/yurtdışı bayi sipariş/onay/iade/finans/marka-içerik portalı. Üç alt proje, üç ayrı `CLAUDE.md`:

- [`backend/CLAUDE.md`](backend/CLAUDE.md) — .NET 10 Clean Architecture API
- [`app/CLAUDE.md`](app/CLAUDE.md) — Flutter (tek kod tabanı: mobil + web)
- [`infra/CLAUDE.md`](infra/CLAUDE.md) — docker-compose lokal ortam

Bu dosya bir index'tir; bir alt klasörde çalışırken (subagent dahil) o klasörün kendi `CLAUDE.md`'sindeki kurallar geçerlidir. Bir işin birden fazla katmanı (örn. backend + Flutter) etkileyeceği durumlarda ilgili tüm alt-`CLAUDE.md` dosyaları birlikte okunmalı.

## Mimari Kararlar ve Faz 1 Kapsamı

Tüm mimari kararların gerekçesi ve netleştirme soru-cevapları `.claude/plans/` altındaki onaylı plan dokümanındadır — yeni bir mimari karar gerektiğinde önce oraya bakılmalı, çelişen bir karar alınacaksa önce kullanıcıyla netleştirilmeli.

Özet: MSSQL, tek Flutter kod tabanı, kendi yazdığımız ASP.NET Core Identity (Keycloak/Azure AD değil), Redis, Serilog→Seq, DB-tabanlı outbox (SAP/SAC entegrasyonu için), TR/EN/RU/AR(RTL)/ES tamamı Faz 1'de. VMI → Faz 2, PASS (araç takip) → Faz 1 dışı.

## Subagent Çalışma Notu

Bu projede görev bazlı subagent kullanımı planlanıyor (örn. backend'de bir görev için ayrı bir subagent, Flutter'da başka biri). Bir subagent'a görev verirken:
- Hangi klasör(ler)de çalışacağını ve o klasörün `CLAUDE.md`'sini okumasını açıkça belirt.
- "Bilinen Tuzaklar" bölümlerini (özellikle `backend/CLAUDE.md` ve `infra/CLAUDE.md`'deki) tekrar keşfetmesin diye görev tanımına dahil et.
- Domain modelindeki `DealerUser` hiyerarşisi ile `EmployeeUser` onay hiyerarşisinin **birbirinden ayrı** iki model olduğunu karıştırmaması için hatırlat — bu en olası kavram karışıklığı noktası.
