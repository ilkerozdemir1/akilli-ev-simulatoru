namespace AkilliEv;

public class Menu
{
    private readonly CihazYoneticisi _yonetici;
    private readonly IReadOnlyList<ISenaryo> _senaryolar;
    private readonly IKayitServisi _kayitServisi;

    public Menu(CihazYoneticisi yonetici, IReadOnlyList<ISenaryo> senaryolar, IKayitServisi kayitServisi)
    {
        _yonetici = yonetici ?? throw new ArgumentNullException(nameof(yonetici));
        _senaryolar = senaryolar ?? throw new ArgumentNullException(nameof(senaryolar));
        _kayitServisi = kayitServisi ?? throw new ArgumentNullException(nameof(kayitServisi));
    }

    public void Calistir()
    {
        while (true)
        {
            MenuyuYazdir();
            string? secim = Console.ReadLine();
            if (secim == null) return; // giris akisi kapandi
            Console.WriteLine();

            switch (secim.Trim())
            {
                case "1": CihazlariListele(); break;
                case "2": CihazEkle(); break;
                case "3": CihazAc(); break;
                case "4": CihazKapat(); break;
                case "5": CihazAyarla(); break;
                case "6": SenaryoCalistir(); break;
                case "7": IslemGecmisiniGoster(); break;
                case "0":
                    Console.WriteLine("Programdan cikiliyor...");
                    return;
                default:
                    Console.WriteLine("Hata: Gecersiz menu secimi.");
                    break;
            }
        }
    }

    private static void MenuyuYazdir()
    {
        Console.WriteLine();
        Console.WriteLine("=== Akilli Ev Simulatoru (Final) ===");
        Console.WriteLine("1 - Cihazlari Listele");
        Console.WriteLine("2 - Cihaz Ekle");
        Console.WriteLine("3 - Cihaz Ac");
        Console.WriteLine("4 - Cihaz Kapat");
        Console.WriteLine("5 - Cihaz Ayarla");
        Console.WriteLine("6 - Senaryo Calistir");
        Console.WriteLine("7 - Islem Gecmisini Goster");
        Console.WriteLine("0 - Cikis");
        Console.Write("Seciminiz: ");
    }

    private static bool SayiOku(string istem, out int sayi)
    {
        Console.Write(istem);
        return int.TryParse(Console.ReadLine(), out sayi);
    }

    // Basarili sonuclar icin bildirimi zaten yonetici gonderdi; yalnizca hatayi goster.
    private static void HatayiGoster(IslemSonucu sonuc)
    {
        if (!sonuc.Basarili)
            Console.WriteLine($"Hata: {sonuc.Mesaj}");
    }

    private void CihazlariListele()
    {
        IReadOnlyList<Cihaz> cihazlar = _yonetici.CihazlariListele();
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Henuz cihaz eklenmedi.");
            return;
        }

        foreach (Cihaz cihaz in cihazlar)
            Console.WriteLine(cihaz.DurumBilgisi());
    }

    private void CihazEkle()
    {
        Console.WriteLine("Cihaz turu: 1 - Lamba, 2 - Klima, 3 - Guvenlik Sistemi");
        if (!SayiOku("Tur: ", out int tur) || tur < 1 || tur > 3)
        {
            Console.WriteLine("Hata: Gecersiz cihaz turu.");
            return;
        }

        if (!SayiOku("Cihaz kimligi (sayi): ", out int id))
        {
            Console.WriteLine("Hata: Kimlik sayi olmalidir.");
            return;
        }

        Console.Write("Cihaz adi: ");
        string ad = (Console.ReadLine() ?? "").Trim();
        if (ad.Length == 0)
        {
            Console.WriteLine("Hata: Cihaz adi bos olamaz.");
            return;
        }

        Cihaz cihaz = tur switch
        {
            1 => new Lamba(id, ad),
            2 => new Klima(id, ad),
            _ => new GuvenlikSistemi(id, ad)
        };

        HatayiGoster(_yonetici.CihazEkle(cihaz));
    }

    private void CihazAc()
    {
        if (!SayiOku("Cihaz kimligi: ", out int id))
        {
            Console.WriteLine("Hata: Kimlik sayi olmalidir.");
            return;
        }

        HatayiGoster(_yonetici.CihazAc(id));
    }

    private void CihazKapat()
    {
        if (!SayiOku("Cihaz kimligi: ", out int id))
        {
            Console.WriteLine("Hata: Kimlik sayi olmalidir.");
            return;
        }

        HatayiGoster(_yonetici.CihazKapat(id));
    }

    private void CihazAyarla()
    {
        if (!SayiOku("Cihaz kimligi: ", out int id))
        {
            Console.WriteLine("Hata: Kimlik sayi olmalidir.");
            return;
        }

        // Ayarlanabilir cihazsa kullaniciya uygun istemi goster.
        string istem = (_yonetici.CihazBul(id) as IAyarlanabilir)?.AyarIstemi ?? "Yeni deger";

        if (!SayiOku($"{istem}: ", out int deger))
        {
            Console.WriteLine("Hata: Lutfen bir sayi giriniz.");
            return;
        }

        HatayiGoster(_yonetici.CihazAyarla(id, deger));
    }

    private void SenaryoCalistir()
    {
        if (_senaryolar.Count == 0)
        {
            Console.WriteLine("Henuz tanimli bir senaryo yok.");
            return;
        }

        Console.WriteLine("Mevcut senaryolar:");
        for (int i = 0; i < _senaryolar.Count; i++)
            Console.WriteLine($"{i + 1} - {_senaryolar[i].Ad}: {_senaryolar[i].Aciklama}");

        if (!SayiOku("Senaryo seciniz: ", out int secim))
        {
            Console.WriteLine("Hata: Lutfen bir sayi giriniz.");
            return;
        }

        if (secim < 1 || secim > _senaryolar.Count)
        {
            Console.WriteLine("Hata: Gecersiz senaryo secimi.");
            return;
        }

        HatayiGoster(_yonetici.SenaryoCalistir(_senaryolar[secim - 1]));
    }

    private void IslemGecmisiniGoster()
    {
        IReadOnlyList<string> kayitlar = _kayitServisi.GecmisiOku();
        if (kayitlar.Count == 0)
        {
            Console.WriteLine("Henuz kayit bulunmamaktadir.");
            return;
        }

        Console.WriteLine("--- Islem Gecmisi ---");
        foreach (string kayit in kayitlar)
            Console.WriteLine(kayit);
    }
}
