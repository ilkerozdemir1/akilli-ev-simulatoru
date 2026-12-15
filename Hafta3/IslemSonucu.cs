namespace AkilliEv;

// Bir islemin basarili olup olmadigini ve mesajini tasir.
// Boylece CihazYoneticisi konsola yazmadan hatayi arayana bildirir.
public class IslemSonucu
{
    public bool Basarili { get; }
    public string Mesaj { get; }

    private IslemSonucu(bool basarili, string mesaj)
    {
        Basarili = basarili;
        Mesaj = mesaj;
    }

    public static IslemSonucu Basari(string mesaj) => new(true, mesaj);

    public static IslemSonucu Hata(string mesaj) => new(false, mesaj);
}
