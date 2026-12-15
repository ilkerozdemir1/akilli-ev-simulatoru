namespace AkilliEv;

public class Menu
{
    private readonly CihazYoneticisi _yonetici;

    public Menu(CihazYoneticisi yonetici)
    {
        _yonetici = yonetici ?? throw new ArgumentNullException(nameof(yonetici));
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
        Console.WriteLine("=== Akilli Ev Simulatoru (Hafta 3) ===");
        Console.WriteLine("1 - Cihazlari Listele");
        Console.WriteLine("2 - Cihaz Ekle");
        Console.WriteLine("3 - Cihaz Ac");
        Console.WriteLine("4 - Cihaz Kapat");
        Console.WriteLine("5 - Cihaz Ayarla");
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
}
