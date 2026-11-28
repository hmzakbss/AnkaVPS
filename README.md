# Mini Vardiya Prim Takip Sistemi

## Proje Özeti

Mini Vardiya Prim Takip Sistemi, vardiya bazında personel üretim ve hatalı ürün kayıtlarını yönetmek, tanımlı iş kurallarına göre günlük ve aylık primleri hesaplamak ve sonuçları raporlamak için geliştirilmiş bir ASP.NET Core MVC uygulamasıdır. Personel yönetimi, günlük üretim girişi, aylık bölüm filtreli prim raporu, personel bazında prim ayrıntısı ve Excel dışa aktarma işlevleri sunar. Veriler SQLite veritabanında saklanır.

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

Migration'ları uygulamak için EF Core komut satırı aracı kurulu olmalıdır. Araç henüz kurulu değilse bir kez yükleyin:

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

Web projesi `appsettings.json` içinde `Data Source=ankavps.db` SQLite bağlantısını kullanır. Uygulama başlangıcında bekleyen migration'lar otomatik uygulanır ve veritabanı boşsa örnek veriler eklenir; bu nedenle yukarıdaki migration komutu ilk çalıştırmadan önce veritabanını elle oluşturmak isteyenler için de kullanılabilir. Geliştirme başlatma profili uygulamayı `http://localhost:5264` adresinde sunar.

## Test Çalıştırma

Depo kök dizininden birim testlerini çalıştırın:

```bash
dotnet test
```

## Varsayımlar Tablosu

Aşağıdaki özet, [docs/varsayimlar.md](docs/varsayimlar.md) karar kaydına dayanır.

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

Bu özet, proje sırasında yerelde tutulan [docs/ai-log.md](docs/ai-log.md) kayıtlarına dayanır. Günlükteki 1–13. adım kayıtları, katmanlı çözümün önemli bölümlerinin, prim hesaplama ve servis kodlarının, testlerin, veri erişimi ile MVC ekranlarının, raporlama ve Excel dışa aktarma işlevlerinin ve örnek verinin yapay zekâ desteğiyle üretildiğini bildirir. Kayıtlar ayrıca geliştiricinin adım planlarını ve proje kararlarını onayladığını, çoğu adımda ek kod değişikliği yapmadığını belirtir; 3. adımda dosyaların geliştirici tarafından oluşturulduğu özellikle kaydedilmiştir.

Günlükte testlerin 6. adımda Windows Uygulama Denetimi (`0x800711C7`) nedeniyle çalıştırılamadığı, sonraki bazı adımlarda derlemenin başarılı olduğu raporlanır. Bu README adımında yapay zekâ dokümantasyon taslağını ve AI günlüğü kaydını hazırlar; geliştirici kapsamı onaylamıştır. AI günlüğü proje sürecinin kaydıdır, bağımsız bir kod veya test denetimi iddiası taşımaz.
