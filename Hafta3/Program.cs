using AkilliEv;

class Program
{
    static void Main()
    {
        // Hangi bildirim servisinin kullanilacagi yalnizca burada belirlenir.
        // SMS eklenirse sadece asagidaki satir degisir.
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();

        var yonetici = new CihazYoneticisi(bildirimServisi);
        var menu = new Menu(yonetici);
        menu.Calistir();
    }
}
