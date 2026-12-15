namespace AkilliEv;

public class KonsolBildirimServisi : IBildirimServisi
{
    public void Gonder(string mesaj)
    {
        Console.WriteLine($"[Bildirim] {mesaj}");
    }
}
