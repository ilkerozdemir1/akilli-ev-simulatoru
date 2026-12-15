namespace AkilliEv;

public interface IKayitServisi
{
    // Bir islemi (zaman damgasiyla) kalici olarak kaydeder.
    void Kaydet(string mesaj);

    // Kayitli satirlari doner. Henuz kayit yoksa bos liste doner.
    IReadOnlyList<string> GecmisiOku();
}
