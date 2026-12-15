# Akıllı Ev Simülatörü

Konsol tabanlı, C# (.NET 8) ile yazılmış bir akıllı ev simülatörü. Proje 4 haftada geliştirilmiştir;
her haftanın çalışan kodu ayrı klasörde durur ve önceki haftalar silinmemiştir.

| Klasör   | İçerik |
|----------|--------|
| `Hafta1` | Cihaz ekleme, listeleme, açma, kapatma (`Cihaz`, `Lamba`, `Klima`, `GuvenlikSistemi`) |
| `Hafta2` | `IAyarlanabilir` ile lamba parlaklığı ve klima sıcaklığı ayarı |
| `Hafta3` | `CihazYoneticisi`, `IBildirimServisi`, `KonsolBildirimServisi`, `Menu` |
| `Hafta4` | **Final:** `ISenaryo` ile otomasyon senaryoları, `DosyaKayitServisi` ile işlem geçmişi |

## Projenin amacı
Evdeki akıllı cihazları (lamba, klima, güvenlik sistemi) yönetmek, yapılan işlemlerden bildirim almak,
hazır senaryolarla birden fazla cihazı tek seferde değiştirmek ve işlem geçmişini dosyada saklamak.
Aynı zamanda OOP ve SOLID prensiplerini uygulamalı olarak göstermektir.

## Temel özellikler
- Cihaz ekleme (aynı kimlik iki kez eklenemez), listeleme, açma, kapatma
- Lamba parlaklığı (%1-%100) ve klima sıcaklığı (16-30 °C) ayarı; geçersiz değerde eski değer korunur
- Her başarılı işlemden sonra bildirim (varsayılan: konsol)
- Senaryolar: **Evden Çıkış** (lambalar ve klimalar kapanır, güvenlik açılır) ve **Gece** (lambalar kapanır,
  klima 24 dereceye ayarlanıp açık kalır, güvenlik açılır)
- İşlemler `islem_gecmisi.txt` dosyasına eklenerek yazılır; program yeniden başlasa da eski kayıtlar silinmez
- Hatalı girişlerde (olmayan kimlik, tekrar eden kimlik, geçersiz değer, kapalı/ayarlanamayan cihaz,
  geçersiz menü ya da senaryo seçimi, sayı yerine metin) program çökmez, kullanıcı bilgilendirilir

## Kullanılan OOP kavramları
- **Encapsulation (Kapsülleme):** `Acik`, `Parlaklik`, `Sicaklik` dışarıdan yalnızca okunur; değişim metotlarla olur
- **Inheritance (Kalıtım):** `Lamba`, `Klima`, `GuvenlikSistemi` → `Cihaz`
- **Polymorphism (Çok biçimlilik):** `DurumBilgisi()` türe göre farklı çalışır; senaryolar `ISenaryo` üzerinden çalışır
- **Abstraction (Soyutlama):** `Cihaz` abstract sınıf; `IAyarlanabilir`, `IBildirimServisi`, `IKayitServisi`, `ISenaryo` arayüzleri

## Kullanılan SOLID prensipleri
- **S:** `Cihaz` sınıfları durum/davranış, `CihazYoneticisi` yönetim, `KonsolBildirimServisi` bildirim,
  `DosyaKayitServisi` dosya işlemleri, `Menu` kullanıcı etkileşimi ile ilgilenir
- **O:** Yeni senaryo, bildirim yöntemi veya kayıt yöntemi mevcut sınıflar değiştirilmeden eklenir
- **L:** Her `Cihaz` alt sınıfı, `Cihaz` beklenen yerde sorunsuz kullanılabilir
- **I:** Küçük ve amaca özel arayüzler; `GuvenlikSistemi` ayar metotlarına zorlanmaz
- **D:** `CihazYoneticisi`, `IBildirimServisi` ve `IKayitServisi` soyutlamalarına bağlıdır; servisler constructor ile verilir

## Programın çalıştırılması
.NET 8 SDK gerekir.

```bash
dotnet run --project Hafta4     # final sürüm
dotnet run --project Hafta1     # önceki haftalar için Hafta1, Hafta2, Hafta3
```

İşlem geçmişi, programın çalıştırıldığı klasörde `islem_gecmisi.txt` olarak oluşur.

### Menü (Hafta 4)
```
1 - Cihazlari Listele      5 - Cihaz Ayarla
2 - Cihaz Ekle            6 - Senaryo Calistir
3 - Cihaz Ac              7 - Islem Gecmisini Goster
4 - Cihaz Kapat           0 - Cikis
```

## Final kontrol listesi
1. Lambayı aç, parlaklığı %70 yap → 2. Klimayı aç, 22 °C yap → 3. Klimaya 35 gir (reddedilmeli, 22 kalmalı) →
4. Lambayı kapat/aç (%70 kalmalı) → 5. Evden Çıkış senaryosunu çalıştır → 6. Lambalar/klimalar kapalı,
güvenlik açık mı kontrol et → 7. İşlem geçmişini göster → 8. Programı kapatıp aç, kayıtlar duruyor mu kontrol et.

> Hafta 3 README sorularının cevapları için bkz. [Hafta3/README.md](Hafta3/README.md)
