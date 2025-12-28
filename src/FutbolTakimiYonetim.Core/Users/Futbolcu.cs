namespace FutbolTakimiYonetim.Core;

public class Futbolcu : Kullanici
{
    public int FormaNo { get; set; }
    public string Pozisyon { get; set; } = "Belirsiz";

    public Sozlesme? Sozlesme { get; private set; }

    public Futbolcu(string adSoyad, string email, int formaNo, string pozisyon)
        : base(adSoyad, email, KullaniciRolu.Futbolcu)
    {
        FormaNo = formaNo;
        Pozisyon = pozisyon;
    }

    public void SozlesmeAta(Sozlesme sozlesme) => Sozlesme = sozlesme;

    public void SozlesmeOnayla()
    {
        if (Sozlesme is null) throw new InvalidOperationException("Sözleşme yok.");
        Sozlesme.Onayla();
    }

    public override string YetkiOzeti()
        => "Futbolcu: sözleşmesini görür ve onaylar; antrenman/maç bilgilerini görüntüler.";
}
