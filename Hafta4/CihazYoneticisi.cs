namespace AkilliEv;

public class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar = new();
    private readonly IBildirimServisi _bildirimServisi;
    private readonly IKayitServisi _kayitServisi;

    // Bildirim ve kayit servisleri disaridan verilir (constructor injection).
    public CihazYoneticisi(IBildirimServisi bildirimServisi, IKayitServisi kayitServisi)
    {
        _bildirimServisi = bildirimServisi
            ?? throw new ArgumentNullException(nameof(bildirimServisi));
        _kayitServisi = kayitServisi
            ?? throw new ArgumentNullException(nameof(kayitServisi));
    }

    public IslemSonucu CihazEkle(Cihaz cihaz)
    {
        ArgumentNullException.ThrowIfNull(cihaz);

        if (CihazBul(cihaz.Id) != null)
            return IslemSonucu.Hata($"{cihaz.Id} kimlikli bir cihaz zaten var.");

        _cihazlar.Add(cihaz);
        return Basarili($"{cihaz.Ad} eklendi.");
    }

    public Cihaz? CihazBul(int id) => _cihazlar.FirstOrDefault(c => c.Id == id);

    public IReadOnlyList<Cihaz> CihazlariListele() => _cihazlar.AsReadOnly();

    public IslemSonucu CihazAc(int id)
    {
        Cihaz? cihaz = CihazBul(id);
        if (cihaz == null) return BulunamadiHatasi(id);
        if (cihaz.Acik) return IslemSonucu.Hata($"{cihaz.Ad} zaten acik.");

        cihaz.Ac();
        return Basarili($"{cihaz.Ad} acildi.");
    }

    public IslemSonucu CihazKapat(int id)
    {
        Cihaz? cihaz = CihazBul(id);
        if (cihaz == null) return BulunamadiHatasi(id);
        if (!cihaz.Acik) return IslemSonucu.Hata($"{cihaz.Ad} zaten kapali.");

        cihaz.Kapat();
        return Basarili($"{cihaz.Ad} kapatildi.");
    }

    public IslemSonucu CihazAyarla(int id, int deger)
    {
        Cihaz? cihaz = CihazBul(id);
        if (cihaz == null) return BulunamadiHatasi(id);

        if (cihaz is not IAyarlanabilir ayarlanabilir)
            return IslemSonucu.Hata($"{cihaz.Ad} ayarlanamayan bir cihazdir.");

        if (!cihaz.Acik)
            return IslemSonucu.Hata($"{cihaz.Ad} kapali. Once cihazi aciniz.");

        if (!ayarlanabilir.Ayarla(deger, out string hata))
            return IslemSonucu.Hata(hata);

        return Basarili($"{cihaz.Ad} {ayarlanabilir.AyarSonucMesaji()}");
    }

    // Yonetici hangi senaryonun calistigini bilmez; yalnizca ISenaryo'yu calistirir.
    public IslemSonucu SenaryoCalistir(ISenaryo senaryo)
    {
        ArgumentNullException.ThrowIfNull(senaryo);

        senaryo.Calistir(this);
        return Basarili($"{senaryo.Ad} senaryosu calistirildi.");
    }

    // Basarili her islemden sonra bildirim gonderilir ve islem dosyaya kaydedilir.
    private IslemSonucu Basarili(string mesaj)
    {
        _bildirimServisi.Gonder(mesaj);
        _kayitServisi.Kaydet(mesaj);
        return IslemSonucu.Basari(mesaj);
    }

    private static IslemSonucu BulunamadiHatasi(int id) =>
        IslemSonucu.Hata($"{id} kimlikli cihaz bulunamadi.");
}
