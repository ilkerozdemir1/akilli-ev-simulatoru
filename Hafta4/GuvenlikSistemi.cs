namespace AkilliEv;

public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int id, string ad) : base(id, ad) { }

    public override string Tur => "Guvenlik";
}
