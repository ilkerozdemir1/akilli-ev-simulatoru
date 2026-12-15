namespace AkilliEv;

public class Klima : Cihaz, IAyarlanabilir
{
    public const int MinSicaklik = 16;
    public const int MaxSicaklik = 30;

    public int Sicaklik { get; private set; } = 24;

    public Klima(int id, string ad) : base(id, ad) { }

    public override string Tur => "Klima";

    public string AyarIstemi => $"Sicaklik ({MinSicaklik}-{MaxSicaklik} derece)";

    public bool Ayarla(int deger, out string hata)
    {
        if (deger < MinSicaklik || deger > MaxSicaklik)
        {
            hata = $"Gecersiz sicaklik. Deger {MinSicaklik} ile {MaxSicaklik} arasinda olmalidir.";
            return false;
        }

        Sicaklik = deger;
        hata = string.Empty;
        return true;
    }

    public string AyarSonucMesaji() => $"{Sicaklik} dereceye ayarlandi.";

    public override string DurumBilgisi() =>
        base.DurumBilgisi() + $" | Sicaklik: {Sicaklik} derece";
}
