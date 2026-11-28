using AnkaVPS.Domain.Entities;
using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Infrastructure.Data;

/// <summary>
/// Uygulama ilk kez çalıştırıldığında demo/test amaçlı başlangıç verilerini yükler.
/// Veritabanı zaten personel içeriyorsa hiçbir şey yapmaz (idempotent).
/// </summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Zaten veri varsa tekrar ekleme
        if (db.Employees.Any())
            return;

        // --- PERSONELLER ---
        // Eski personel: işe giriş tarihi 30 günden daha önce → normal hedef
        // Yeni personel: işe giriş tarihi son 30 gün içinde → %70 hedef

        var bugun = DateOnly.FromDateTime(DateTime.Today);

        var personeller = new List<Employee>
        {
            // Eski personeller (normal hedef)
            new() { SicilNo = "K001", FullName = "Ahmet Yılmaz",  Department = Department.Kesim,     HireDate = bugun.AddDays(-120) },
            new() { SicilNo = "D001", FullName = "Fatma Şahin",   Department = Department.Dikim,      HireDate = bugun.AddDays(-90)  },
            new() { SicilNo = "P001", FullName = "Mehmet Kaya",   Department = Department.Paketleme,  HireDate = bugun.AddDays(-60)  },

            // Yeni personeller (ilk 30 gün → %70 hedef indirimi)
            new() { SicilNo = "K002", FullName = "Ayşe Demir",    Department = Department.Kesim,     HireDate = bugun.AddDays(-10)  },
            new() { SicilNo = "D002", FullName = "Ali Çelik",     Department = Department.Dikim,      HireDate = bugun.AddDays(-5)   },
            new() { SicilNo = "P002", FullName = "Zeynep Arslan", Department = Department.Paketleme,  HireDate = bugun.AddDays(-20)  },
        };

        db.Employees.AddRange(personeller);
        db.SaveChanges(); // ID'lerin atanması için önce kaydet

        // --- ÜRETİM KAYITLARI ---
        // Mevcut ay için kayıtlar oluştur; birçok senaryo kapsanır.
        var yil = bugun.Year;
        var ay = bugun.Month;

        // Ayın başlangıç gününü hesapla (ayın 1'i veya personel işe giriş tarihi, hangisi sonraysa)
        DateOnly AyBaslangic(Employee p) =>
            p.HireDate > new DateOnly(yil, ay, 1) ? p.HireDate : new DateOnly(yil, ay, 1);

        var kayitlar = new List<ProductionRecord>();

        // --- AHMET YILMAZ (K001) | Kesim | Hedef: 400 | Birim: 0,80₺ ---
        // Senaryo: Çoğu gün prim kazanır; bir gün hata oranı yüksek, bir gün hedef altı
        var ahmet = personeller[0];
        var ahmetBaslangic = AyBaslangic(ahmet);
        kayitlar.AddRange(new[]
        {
            // Prim kazandıran – gündüz: net 450, (450-400)*0.80 = 40.00₺
            new ProductionRecord { Employee = ahmet, Date = ahmetBaslangic,          Shift = Shift.Gunduz, ProducedQuantity = 460,  DefectiveQuantity = 10  },
            // Prim kazandıran – gece: net 480, (480-400)*0.80*1.20 = 76.80₺
            new ProductionRecord { Employee = ahmet, Date = ahmetBaslangic.AddDays(1), Shift = Shift.Gece,   ProducedQuantity = 500,  DefectiveQuantity = 20  },
            // Hata oranı >%5 → prim yok (%6 hata)
            new ProductionRecord { Employee = ahmet, Date = ahmetBaslangic.AddDays(2), Shift = Shift.Gunduz, ProducedQuantity = 500,  DefectiveQuantity = 30  },
            // Hedef altı → prim yok
            new ProductionRecord { Employee = ahmet, Date = ahmetBaslangic.AddDays(3), Shift = Shift.Gunduz, ProducedQuantity = 380,  DefectiveQuantity = 5   },
            // Prim kazandıran – gündüz: net 500, (500-400)*0.80 = 80.00₺
            new ProductionRecord { Employee = ahmet, Date = ahmetBaslangic.AddDays(4), Shift = Shift.Gunduz, ProducedQuantity = 510,  DefectiveQuantity = 10  },
            // Net adet hedefe tam eşit → prim 0
            new ProductionRecord { Employee = ahmet, Date = ahmetBaslangic.AddDays(5), Shift = Shift.Gunduz, ProducedQuantity = 410,  DefectiveQuantity = 10  },
            // Prim kazandıran – gece: net 500, (500-400)*0.80*1.20 = 96.00₺
            new ProductionRecord { Employee = ahmet, Date = ahmetBaslangic.AddDays(6), Shift = Shift.Gece,   ProducedQuantity = 520,  DefectiveQuantity = 20  },
        });

        // --- FATMA ŞAHİN (D001) | Dikim | Hedef: 250 | Birim: 1,50₺ ---
        // Senaryo: PDF doğrulama örneği (60.00₺) ve çeşitli durumlar
        var fatma = personeller[1];
        var fatmaBaslangic = AyBaslangic(fatma);
        kayitlar.AddRange(new[]
        {
            // Doğrulama örneği: 300 üretilen, 10 hatalı → hata %3.3, net 290, 40*1.50=60.00₺
            new ProductionRecord { Employee = fatma, Date = fatmaBaslangic,            Shift = Shift.Gunduz, ProducedQuantity = 300,  DefectiveQuantity = 10  },
            // Prim kazandıran – gece
            new ProductionRecord { Employee = fatma, Date = fatmaBaslangic.AddDays(1), Shift = Shift.Gece,   ProducedQuantity = 320,  DefectiveQuantity = 5   },
            // Hata oranı tam %5 → prim var (kural: "aşarsa" der)
            new ProductionRecord { Employee = fatma, Date = fatmaBaslangic.AddDays(2), Shift = Shift.Gunduz, ProducedQuantity = 300,  DefectiveQuantity = 15  },
            // Üretim 0 → prim yok
            new ProductionRecord { Employee = fatma, Date = fatmaBaslangic.AddDays(3), Shift = Shift.Gunduz, ProducedQuantity = 1,    DefectiveQuantity = 1   },
            // Prim kazandıran
            new ProductionRecord { Employee = fatma, Date = fatmaBaslangic.AddDays(4), Shift = Shift.Gunduz, ProducedQuantity = 350,  DefectiveQuantity = 5   },
            // Prim kazandıran – gece
            new ProductionRecord { Employee = fatma, Date = fatmaBaslangic.AddDays(5), Shift = Shift.Gece,   ProducedQuantity = 340,  DefectiveQuantity = 10  },
        });

        // --- MEHMET KAYA (P001) | Paketleme | Hedef: 600 | Birim: 0,40₺ ---
        // Senaryo: Yoğun üretim – 5.000₺ sınırına yaklaşma
        var mehmet = personeller[2];
        var mehmetBaslangic = AyBaslangic(mehmet);
        kayitlar.AddRange(new[]
        {
            // Yüksek üretim günleri – 5000₺ tavanını zorlamak için
            new ProductionRecord { Employee = mehmet, Date = mehmetBaslangic,            Shift = Shift.Gunduz, ProducedQuantity = 1200, DefectiveQuantity = 10  },
            new ProductionRecord { Employee = mehmet, Date = mehmetBaslangic.AddDays(1), Shift = Shift.Gece,   ProducedQuantity = 1300, DefectiveQuantity = 20  },
            new ProductionRecord { Employee = mehmet, Date = mehmetBaslangic.AddDays(2), Shift = Shift.Gunduz, ProducedQuantity = 1150, DefectiveQuantity = 15  },
            new ProductionRecord { Employee = mehmet, Date = mehmetBaslangic.AddDays(3), Shift = Shift.Gece,   ProducedQuantity = 1250, DefectiveQuantity = 10  },
            new ProductionRecord { Employee = mehmet, Date = mehmetBaslangic.AddDays(4), Shift = Shift.Gunduz, ProducedQuantity = 1100, DefectiveQuantity = 5   },
            new ProductionRecord { Employee = mehmet, Date = mehmetBaslangic.AddDays(5), Shift = Shift.Gece,   ProducedQuantity = 1200, DefectiveQuantity = 20  },
            new ProductionRecord { Employee = mehmet, Date = mehmetBaslangic.AddDays(6), Shift = Shift.Gunduz, ProducedQuantity = 1300, DefectiveQuantity = 10  },
            new ProductionRecord { Employee = mehmet, Date = mehmetBaslangic.AddDays(7), Shift = Shift.Gece,   ProducedQuantity = 1200, DefectiveQuantity = 15  },
        });

        // --- AYŞE DEMİR (K002) | Kesim | Yeni personel → hedef 280 ---
        var ayse = personeller[3];
        var ayseBaslangic = AyBaslangic(ayse);
        kayitlar.AddRange(new[]
        {
            // Yeni personel; hedef 280 → prim kazanıyor
            new ProductionRecord { Employee = ayse, Date = ayseBaslangic,            Shift = Shift.Gunduz, ProducedQuantity = 320, DefectiveQuantity = 5  },
            // Yeni personel hedefin altında
            new ProductionRecord { Employee = ayse, Date = ayseBaslangic.AddDays(1), Shift = Shift.Gunduz, ProducedQuantity = 270, DefectiveQuantity = 5  },
            // Yeni personel – gece vardiyası + %20 ek
            new ProductionRecord { Employee = ayse, Date = ayseBaslangic.AddDays(2), Shift = Shift.Gece,   ProducedQuantity = 350, DefectiveQuantity = 10 },
        });

        // --- ALİ ÇELİK (D002) | Dikim | Yeni personel → hedef 175 ---
        var ali = personeller[4];
        var aliBaslangic = AyBaslangic(ali);
        kayitlar.AddRange(new[]
        {
            // Yeni personel – prim kazanıyor
            new ProductionRecord { Employee = ali, Date = aliBaslangic,            Shift = Shift.Gunduz, ProducedQuantity = 220, DefectiveQuantity = 5  },
            // Hata oranı >%5 → prim yok
            new ProductionRecord { Employee = ali, Date = aliBaslangic.AddDays(1), Shift = Shift.Gunduz, ProducedQuantity = 200, DefectiveQuantity = 15 },
        });

        // --- ZEYNEP ARSLAN (P002) | Paketleme | Yeni personel → hedef 420 ---
        var zeynep = personeller[5];
        var zeynepBaslangic = AyBaslangic(zeynep);
        kayitlar.AddRange(new[]
        {
            // Yeni personel – prim kazanıyor
            new ProductionRecord { Employee = zeynep, Date = zeynepBaslangic,            Shift = Shift.Gunduz, ProducedQuantity = 500, DefectiveQuantity = 10 },
            // Yeni personel – gece vardiyası
            new ProductionRecord { Employee = zeynep, Date = zeynepBaslangic.AddDays(1), Shift = Shift.Gece,   ProducedQuantity = 550, DefectiveQuantity = 15 },
            // Hedef altı
            new ProductionRecord { Employee = zeynep, Date = zeynepBaslangic.AddDays(2), Shift = Shift.Gunduz, ProducedQuantity = 410, DefectiveQuantity = 5  },
        });

        db.ProductionRecords.AddRange(kayitlar);
        db.SaveChanges();
    }
}
