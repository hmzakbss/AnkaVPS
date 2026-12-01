# AnkaVPS — Mini Vardiya Prim Takip Sistemi

## Proje Özeti

AnkaVPS (Mini Vardiya Prim Takip Sistemi), vardiya bazında personel üretim ve hatalı ürün kayıtlarını yönetmek, tanımlı iş kurallarına göre günlük ve aylık primleri hesaplamak ve sonuçları raporlamak için geliştirilmiş bir ASP.NET Core MVC uygulamasıdır. Personel yönetimi, günlük üretim girişi, aylık bölüm filtreli prim raporu, personel bazında prim ayrıntısı ve Excel dışa aktarma işlevleri sunar. Veriler SQLite veritabanında saklanır.

## Mimari ve Katman Yapısı

Çözüm, sorumlulukları ayrılmış dört uygulama katmanı ile birim test projesinden oluşur:

| Katman | Sorumluluk |
|---|---|
| **Domain** (`src/Domain`) | Personel ve üretim kaydı varlıkları ile bölüm ve vardiya türleri gibi temel iş kavramlarını içerir. Başka uygulama katmanına bağımlı değildir. |
| **Application** (`src/Application`) | Prim hesaplama kuralları ve uygulama servisleri, DTO'lar ve arayüzleri barındırır. Domain katmanına bağımlıdır. |
| **Infrastructure** (`src/Infrastructure`) | EF Core `DbContext`, SQLite yapılandırması, migration'lar, başlangıç verisi ve repository uygulamalarını içerir. Application arayüzlerini uygular ve Application katmanına bağımlıdır. |
| **Web** (`src/Web`) | ASP.NET Core MVC arayüzü, controller'lar, view modelleri, görünümler ve uygulama başlangıç yapılandırmasını içerir. Application servislerini ve Infrastructure kayıtlarını kullanır. |

Bağımlılık yönü iç katmanlara doğrudur: `Application → Domain`, `Infrastructure → Application`, `Web → Application + Infrastructure`. Domain dış katmanlara bağımlı değildir. `tests/Tests` içindeki xUnit projesi Application ve Domain katmanlarını doğrular.

## Kurulum ve Çalıştırma

Makinede .NET 8 SDK bulunmalıdır. Depo kök dizininde bağımlılıkları geri yükleyin:

```bash
dotnet restore AnkaVPS.slnx
```

Uygulama başlatılırken bekleyen migration'lar otomatik uygulanır; normal çalıştırma için EF Core komut satırı aracına gerek yoktur. Migration'ları elle uygulamak isterseniz aracı kurup aşağıdaki komutları çalıştırabilirsiniz. Araç henüz kurulu değilse bir kez yükleyin:

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```

Ardından, çözüm kök dizininden veritabanını güncelleyin:

```bash
dotnet ef database update --project src/Infrastructure/AnkaVPS.Infrastructure.csproj --startup-project src/Web/AnkaVPS.Web.csproj
```

Uygulamayı başlatın:

```bash
dotnet run --project src/Web/AnkaVPS.Web.csproj
```

SQLite bağlantı dizesi [`src/Web/appsettings.json`](src/Web/appsettings.json) içindeki `Data Source=ankavps.db` ayarıdır. Veritabanı dosyası uygulamanın çalışma dizininde `ankavps.db` adıyla oluşturulur. Uygulama açılışta bekleyen migration'ları uygular ve veritabanında personel yoksa örnek verileri ekler. Geliştirme başlatma profili uygulamayı `http://localhost:5264` adresinde sunar.

## Test Çalıştırma

Depo kök dizininden birim testlerini çalıştırın:

```bash
dotnet test
```

## Varsayımlar Tablosu

Aşağıdaki özet, uygulamada kullanılan varsayımları belirtir.

| Konu | Uygulanan varsayım / karar |
|---|---|
| Proje adları ve konumu | Katmanlar `AnkaVPS.*` adlarını kullanır; Web projesi `src/Web` altındadır. |
| Hata oranı tam %5 | Prim hesabına uygundur; prim engeli yalnızca oran %5'i aştığında uygulanır. |
| Net üretim hedefe eşit | Hedef aşılmadığı için prim oluşmaz. |
| Üretilen miktar sıfır | Hata oranı tanımsız kabul edilir; prim verilmez ve neden belirtilir. |
| Hatalı miktar üretilenden fazla | Kayıt doğrulama hatasıyla reddedilir. |
| Negatif miktarlar | Doğrulama hatasıyla reddedilir. |
| Hedefin ölçüm kapsamı | Hedef günlük toplam olarak birleştirilmez; her vardiya kaydı ayrı değerlendirilir. |
| İlk 30 gün | İşe giriş günü 1. gün sayılır; işe giriş tarihi ile sonraki 29 gün, yani 30. gün dahil edilir. 31. gün dahil değildir. |
| İşe giriş öncesi kayıt | Engellenir. |
| Bölüm değişikliğinin geçmişe etkisi | Geçmiş primler güncel bölüm bilgisine göre hesaplanır; bölüm geçmişi tutulmaz. |
| Sicil numarası | Benzersiz olmalıdır. |
| Aynı gün ve vardiya için tekrar | Aynı personel, gün ve vardiya için ikinci üretim kaydı servis ve veritabanı benzersiz indeksi tarafından engellenir. |

## Yapay Zekâ Kullanımı

Yapay zekâdan geliştirme sürecinde ağırlıklı olarak danışmanlık amacıyla yararlanıldı: isterleri yorumlama, mimari seçenekleri değerlendirme, belirsiz noktaları ve varsayımları belirleme, uygulama adımlarını planlama ve hata senaryolarını gözden geçirme. Kod, test ve dokümantasyon çalışmalarında da yapay zekâ önerilerinden yararlanıldı; geliştirici önerileri değerlendirip proje kararlarını verdi ve uygun gördüklerini uygulamaya dahil etti.

Geliştiricinin yerel ortamında `dotnet test` komutu 20 test durumunu başarıyla çalıştırdı. Bu sonuç birim testlerine aittir; web ekranları ve Excel indirme akışı için uçtan uca test sonucu değildir.
