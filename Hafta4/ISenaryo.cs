namespace AkilliEv;

public interface ISenaryo
{
    string Ad { get; }
    string Aciklama { get; }

    // Senaryo cihazlari dogrudan degil, yonetici uzerinden degistirir;
    // boylece bildirim ve kayit islemleri de otomatik yapilir.
    void Calistir(CihazYoneticisi yonetici);
}
