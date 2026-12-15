namespace AkilliEv;

public interface IAyarlanabilir
{
    // Kullaniciya sorulacak metin. Ornek: "Parlaklik (%1-%100)"
    string AyarIstemi { get; }

    // Degeri ayarlar. Gecersizse false doner ve hata mesajini verir.
    bool Ayarla(int deger, out string hata);

    // Basarili ayardan sonra cihaz adinin ardina eklenecek metin.
    string AyarSonucMesaji();
}
