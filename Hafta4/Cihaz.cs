namespace AkilliEv;

public abstract class Cihaz
{
    public int Id { get; }
    public string Ad { get; }
    public bool Acik { get; private set; }

    protected Cihaz(int id, string ad)
    {
        Id = id;
        Ad = ad;
    }

    public abstract string Tur { get; }

    public void Ac() => Acik = true;

    public void Kapat() => Acik = false;

    public virtual string DurumBilgisi() =>
        $"[{Id}] {Tur,-10} {Ad,-20} {(Acik ? "Acik" : "Kapali")}";
}
