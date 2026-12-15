using AkilliEv;

class Program
{
    static readonly List<Cihaz> cihazlar = new();

    static void Main()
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
                case "3": DurumDegistir(ac: true); break;
                case "4": DurumDegistir(ac: false); break;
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

    static void MenuyuYazdir()
    {
        Console.WriteLine();
        Console.WriteLine("=== Akilli Ev Simulatoru (Hafta 2) ===");
        Console.WriteLine("1 - Cihazlari Listele");
        Console.WriteLine("2 - Cihaz Ekle");
        Console.WriteLine("3 - Cihaz Ac");
        Console.WriteLine("4 - Cihaz Kapat");
        Console.WriteLine("5 - Cihaz Ayarla");
        Console.WriteLine("0 - Cikis");
        Console.Write("Seciminiz: ");
    }

    static Cihaz? CihazBul(int id) => cihazlar.FirstOrDefault(c => c.Id == id);

    static bool SayiOku(string istem, out int sayi)
    {
        Console.Write(istem);
        return int.TryParse(Console.ReadLine(), out sayi);
    }

    static void CihazlariListele()
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Henuz cihaz eklenmedi.");
            return;
        }

        foreach (Cihaz cihaz in cihazlar)
            Console.WriteLine(cihaz.DurumBilgisi());
    }

    static void CihazEkle()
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

        if (CihazBul(id) != null)
        {
            Console.WriteLine($"Hata: {id} kimlikli bir cihaz zaten var.");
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

        cihazlar.Add(cihaz);
        Console.WriteLine($"{cihaz.Ad} eklendi.");
    }

    static void DurumDegistir(bool ac)
    {
        if (!SayiOku("Cihaz kimligi: ", out int id))
        {
            Console.WriteLine("Hata: Kimlik sayi olmalidir.");
            return;
        }

        Cihaz? cihaz = CihazBul(id);
        if (cihaz == null)
        {
            Console.WriteLine($"Hata: {id} kimlikli cihaz bulunamadi.");
            return;
        }

        if (ac)
        {
            cihaz.Ac();
            Console.WriteLine($"{cihaz.Ad} acildi.");
        }
        else
        {
            cihaz.Kapat();
            Console.WriteLine($"{cihaz.Ad} kapatildi.");
        }
    }

    static void CihazAyarla()
    {
        if (!SayiOku("Cihaz kimligi: ", out int id))
        {
            Console.WriteLine("Hata: Kimlik sayi olmalidir.");
            return;
        }

        Cihaz? cihaz = CihazBul(id);
        if (cihaz == null)
        {
            Console.WriteLine($"Hata: {id} kimlikli cihaz bulunamadi.");
            return;
        }

        if (cihaz is not IAyarlanabilir ayarlanabilir)
        {
            Console.WriteLine($"Hata: {cihaz.Ad} ayarlanamayan bir cihazdir.");
            return;
        }

        if (!cihaz.Acik)
        {
            Console.WriteLine($"Hata: {cihaz.Ad} kapali. Once cihazi aciniz.");
            return;
        }

        if (!SayiOku($"{ayarlanabilir.AyarIstemi}: ", out int deger))
        {
            Console.WriteLine("Hata: Lutfen bir sayi giriniz.");
            return;
        }

        if (!ayarlanabilir.Ayarla(deger, out string hata))
        {
            Console.WriteLine($"Hata: {hata}");
            return;
        }

        Console.WriteLine($"{cihaz.Ad} {ayarlanabilir.AyarSonucMesaji()}");
    }
}
