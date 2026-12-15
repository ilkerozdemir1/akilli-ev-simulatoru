using AkilliEv;

class Program
{
    static void Main()
    {
        // Butun bagimliliklar yalnizca burada olusturulup birbirine baglanir.
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        IKayitServisi kayitServisi = new DosyaKayitServisi();

        var yonetici = new CihazYoneticisi(bildirimServisi, kayitServisi);

        var senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };

        var menu = new Menu(yonetici, senaryolar, kayitServisi);
        menu.Calistir();
    }
}
