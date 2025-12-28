namespace FutbolTakimiYonetim.Core;

public class Antrenor : Kullanici
{
    public Antrenor(string adSoyad, string email)
        : base(adSoyad, email, KullaniciRolu.Antrenor) { }

    public Antrenman AntrenmanPlaniOlustur(DateTime tarih, TimeSpan saat, string program)
        => new(tarih, saat, program);

    public PerformansRaporu PerformansRaporuGir(Futbolcu futbolcu, int hiz, int dayaniklilik, string yorum)
        => new(futbolcu, hiz, dayaniklilik, yorum);

    public override string YetkiOzeti()
        => "Antrenör: antrenman planı oluşturur, performans raporu girer.";
}
