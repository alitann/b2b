# Infra — Lokal Docker Ortamı

Tüm lokal geliştirme `infra/docker-compose.yml` üzerinden yürür. Gerçek SAP/SAC ortamlarına lokalde erişim **yok** — `sap-mock`/`sac-mock` bunun yerine geçer.

## Servisler

| Servis | İmaj | Amaç | Port |
|---|---|---|---|
| `api` | `../backend/Dockerfile` | Backend REST API | 5080→8080 |
| `mssql` | `mcr.microsoft.com/mssql/server:2022-latest` | Ana veritabanı | 1433 |
| `redis` | `redis:7-alpine` | Cache | 6379 |
| `seq` | `datalust/seq:latest` | Log görüntüleme (Serilog sink) | 8081 (UI), 5341 (ingestion) |
| `minio` | `minio/minio:latest` | Medya (S3 uyumlu, prod'daki lokal sunucunun dev karşılığı) | 9000, 9001 (console) |
| `mailhog` | `mailhog/mailhog:latest` | Fake SMTP + web UI (gerçek Graph API çağrısı yerine dev'de kullanılır) | 8025 (UI), 1025 (SMTP) |
| `sap-mock` | `wiremock/wiremock:3.9.1` | SAP REST stub | 8091 |
| `sac-mock` | `wiremock/wiremock:3.9.1` | SAC (araç doluluk) stub | 8092 |

## Mock Servisleri Genişletme

Yeni bir SAP/SAC endpoint'i simüle etmek için `infra/mocks/sap/mappings/` veya `infra/mocks/sac/mappings/` altına yeni bir WireMock mapping JSON'ı eklemek yeterli — servis yeniden başlatılınca (`docker compose restart sap-mock`) otomatik yüklenir, kod yazmaya gerek yok. Örnek: `infra/mocks/sap/mappings/get-products.json`, `post-orders.json`.

## Komutlar

```bash
cd infra
docker compose up -d --build     # tüm stack (ilk seferde imaj indirir/derler, uzun sürebilir)
docker compose ps                # durum
docker compose logs <servis> -f  # log takibi
docker compose down               # durdur (volume'lar kalır)
docker compose down -v            # durdur + verileri sil (mssql/minio data dahil)
```

## Bilinen Tuzaklar (bir kez yaşandı, tekrar düşmeyin)

1. **macOS'ta port 5000 çakışır.** AirPlay Receiver/ControlCenter port 5000'i dinler. Bu yüzden `api` servisi bilinçli olarak `5080:8080` olarak maplendi — 5000'e geri döndürmeyin.
2. **`backend/.dockerignore` şart.** Yoksa host'ta biriken `bin/`/`obj/` klasörleri build context'ine girip container restore'unu bozar (detay: `backend/CLAUDE.md`).
3. **Seq, `SEQ_FIRSTRUN_NOAUTHENTICATION=true` olmadan başlamaz.** Yeni Seq sürümleri ilk çalıştırmada admin şifresi veya bu env var'ı zorunlu kılıyor; docker-compose.yml'de zaten ayarlı, silmeyin.
4. Apple Silicon'da `mssql` ve `mailhog` imajları `linux/amd64` olarak çekiliyor (ARM64 native imaj yok) — Rosetta emülasyonuyla çalışıyor, bu normal ve beklenen bir uyarı, hata değil.

## Ortam Değişkenleri

`.env.example` → `.env` olarak kopyalanabilir (`MSSQL_SA_PASSWORD`, `MINIO_ROOT_USER`, `MINIO_ROOT_PASSWORD`). `.env` gitignore'da, gerçek/paylaşılan bir sırsa asla commit edilmemeli — buradaki varsayımlar sadece lokal dev içindir.
