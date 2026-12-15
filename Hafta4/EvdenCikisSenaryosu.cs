namespace AkilliEv;

public class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad => "Evden Cikis";

    public string Aciklama => "Tum lambalar ve klimalar kapatilir, guvenlik sistemi acilir.";

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz cihaz in yonetici.CihazlariListele())
        {
            switch (cihaz)
            {
                case Lamba or Klima when cihaz.Acik:
                    yonetici.CihazKapat(cihaz.Id);
                    break;

                case GuvenlikSistemi when !cihaz.Acik:
                    yonetici.CihazAc(cihaz.Id);
                    break;
            }
        }
    }
}
