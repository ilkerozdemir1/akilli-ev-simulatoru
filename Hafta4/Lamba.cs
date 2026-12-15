namespace AkilliEv;

public class Lamba : Cihaz, IAyarlanabilir
{
    public const int MinParlaklik = 1;
    public const int MaxParlaklik = 100;

    public int Parlaklik { get; private set; } = MaxParlaklik;

    public Lamba(int id, string ad) : base(id, ad) { }

    public override string Tur => "Lamba";

    public string AyarIstemi => $"Parlaklik (%{MinParlaklik}-%{MaxParlaklik})";

    public bool Ayarla(int deger, out string hata)
    {
        if (deger < MinParlaklik || deger > MaxParlaklik)
        {
            hata = $"Gecersiz parlaklik. Deger %{MinParlaklik} ile %{MaxParlaklik} arasinda olmalidir.";
            return false;
        }

        Parlaklik = deger;
        hata = string.Empty;
        return true;
    }

    public string AyarSonucMesaji() => $"parlakligi %{Parlaklik} olarak ayarlandi.";

    public override string DurumBilgisi() =>
        base.DurumBilgisi() + $" | Parlaklik: %{Parlaklik}";
}
