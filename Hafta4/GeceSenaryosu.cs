namespace AkilliEv;

public class GeceSenaryosu : ISenaryo
{
    private const int GeceSicakligi = 24;

    public string Ad => "Gece";

    public string Aciklama =>
        $"Lambalar kapatilir, klima {GeceSicakligi} dereceye ayarlanip acik birakilir, guvenlik sistemi acilir.";

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz cihaz in yonetici.CihazlariListele())
        {
            switch (cihaz)
            {
                case Lamba when cihaz.Acik:
                    yonetici.CihazKapat(cihaz.Id);
                    break;

                case Klima:
                    if (!cihaz.Acik)
                        yonetici.CihazAc(cihaz.Id);
                    yonetici.CihazAyarla(cihaz.Id, GeceSicakligi);
                    break;

                case GuvenlikSistemi when !cihaz.Acik:
                    yonetici.CihazAc(cihaz.Id);
                    break;
            }
        }
    }
}
