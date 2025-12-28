namespace FutbolTakimiYonetim.Core;

public class Baskan : Kullanici
{
    public Baskan(string adSoyad, string email)
        : base(adSoyad, email, KullaniciRolu.Baskan) { }

    public Sozlesme SozlesmeOlustur(Futbolcu futbolcu, DateTime baslangic, DateTime bitis, decimal maas)
        => new(futbolcu, baslangic, bitis, maas);

    public Mac MacDuzenle(DateTime tarih, string rakipTakim)
        => new(tarih, rakipTakim);

    public override string YetkiOzeti()
        => "Başkan: sözleşme oluşturur/yeniler, maç düzenler, işlemleri onaylar.";
}
