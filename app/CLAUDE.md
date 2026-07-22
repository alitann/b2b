# App — Bayi Portal (Flutter, mobil + web tek kod tabanı)

Tek Flutter projesi hem mobil (Android/iOS) hem web'e derlenir — ayrı bir web projesi **yok**, responsive/adaptive layout ile aynı `lib/` kod tabanı kullanılır.

## Klasör Yapısı

```
lib/
  core/
    network/       Dio client + auth interceptor (api_client.dart)
    storage/        flutter_secure_storage sarmalayıcısı (token'lar burada tutulur, DB yok)
    theme/          AppTheme
    i18n/
      arb/          çeviri kaynakları (app_tr.arb şablon, app_en/ru/ar/es.arb)
      gen/           `flutter gen-l10n` çıktısı — elle düzenlenmez, .gitignore'da olmayabilir, kontrol et
    notifications/  FCM entegrasyonu (henüz iskelet)
    di/             get_it/injectable kayıtları (henüz iskelet)
  features/
    <feature>/
      domain/        entity + repository arayüzü (Equatable, framework'süz)
      data/          repository implementasyonu (Dio üzerinden HTTP)
      presentation/  Cubit + state + sayfalar (flutter_bloc)
```

Mevcut feature'lar: `auth` (tam örnek — domain/data/presentation uçtan uca yazıldı), `orders_domestic`, `orders_international`, `returns`, `finance`, `announcements`, `brand_media`, `favorites` (bunlar henüz sadece klasör, içi boş).

## `auth` Feature'ı — Referans Pattern

Yeni bir feature yazarken `features/auth` birebir kopyalanacak şablon:
- `domain/portal_user.dart` — Equatable entity
- `domain/auth_repository.dart` — soyut arayüz
- `data/auth_repository_impl.dart` — Dio ile gerçek implementasyon (backend endpoint'i henüz yok, `/api/v1/auth/login` sözleşmesi varsayımsal)
- `presentation/cubit/auth_state.dart` + `auth_cubit.dart` — sealed state sınıfları, try/catch ile `AuthFailure` emit deseni
- `presentation/pages/login_page.dart` — `BlocBuilder`/`BlocListener`, `AppLocalizations.of(context)!` ile metin

Test şablonu: `test/features/auth/auth_cubit_test.dart` — `bloc_test` + `mocktail`, repository mock'lanır, cubit'in state sırası doğrulanır. Yeni feature'ların cubit'leri de aynı şekilde test edilmeli (TDD).

## Diller / RTL

Kaynak dosyalar `lib/core/i18n/arb/*.arb`. **Şablon dosya `app_tr.arb`'dir** — yeni bir metin önce oraya eklenir, sonra `en/ru/ar/es` dosyalarına çevrilir, sonra `flutter gen-l10n` çalıştırılır. Arapça (`ar`) için RTL otomatik gelir (Flutter, `Localizations`/`Directionality` üzerinden locale'e göre kendisi karar verir) — ekstra bir "RTL modu" kodu yazmaya gerek yok, sadece yeni bir widget eklerken `EdgeInsetsDirectional`/`AlignmentDirectional` gibi yön-bağımsız API'ler tercih edilmeli (sabit `left`/`right` değil).

## Komutlar

```bash
flutter pub get
flutter gen-l10n                                          # arb değiştikten sonra ZORUNLU
dart run build_runner build --delete-conflicting-outputs  # retrofit/json/injectable codegen
flutter analyze
flutter test
flutter run -d chrome                                      # web
flutter run                                                 # bağlı cihaz/emulator — mobil
```

## Konvansiyonlar

- State management: **BLoC/Cubit** — yeni feature'lar için `Cubit` tercih edilir (basit senaryolar), event-driven karmaşık akışlar için `Bloc`.
- API erişimi: Retrofit + Dio; backend'in `Api` katmanındaki controller sözleşmesiyle eşleşmeli (bkz. `backend/CLAUDE.md`).
- Mobil **online-only** — offline senkronizasyon/lokal DB yok, sadece token için `flutter_secure_storage`.
- 3D ürün görseli için `model_viewer_plus` kullanılacak (henüz hiçbir feature'da entegre edilmedi).
