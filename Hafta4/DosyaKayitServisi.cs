using System.Globalization;

namespace AkilliEv;

public class DosyaKayitServisi : IKayitServisi
{
    private readonly string _dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
    {
        _dosyaYolu = dosyaYolu;
    }

    // Kayitlar dosyanin sonuna eklenir; onceki kayitlar silinmez.
    public void Kaydet(string mesaj)
    {
        string zaman = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        string satir = $"[{zaman}] {mesaj}{Environment.NewLine}";

        try
        {
            File.AppendAllText(_dosyaYolu, satir);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Uyari: Islem kaydi dosyaya yazilamadi.");
        }
    }

    // Dosya yoksa program hata vermez; bos liste doner.
    public IReadOnlyList<string> GecmisiOku()
    {
        if (!File.Exists(_dosyaYolu))
            return Array.Empty<string>();

        try
        {
            return File.ReadAllLines(_dosyaYolu);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Uyari: Islem gecmisi dosyasi okunamadi.");
            return Array.Empty<string>();
        }
    }
}
