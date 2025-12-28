namespace FutbolTakimiYonetim.Core;

public static class VeriDeposu
{
    public static List<Kullanici> Kullanicilar { get; } = new();
    public static List<Futbolcu> Futbolcular { get; } = new();
    public static List<Sozlesme> Sozlesmeler { get; } = new();
    public static List<Mac> Maclar { get; } = new();
    public static List<Antrenman> Antrenmanlar { get; } = new();
    public static List<PerformansRaporu> PerformansRaporlari { get; } = new();

    // Log sistemi kaldırıldı.

    static VeriDeposu()
    {
        var baskan = new Baskan("Başkan Örnek", "baskan@kulup.com");
        var antrenor = new Antrenor("Antrenör Örnek", "antrenor@kulup.com");
        var f1 = new Futbolcu("Futbolcu Ali", "ali@kulup.com", 10, "Forvet");
        var f2 = new Futbolcu("Futbolcu Veli", "veli@kulup.com", 5, "Defans");

        Kullanicilar.AddRange([baskan, antrenor, f1, f2]);
        Futbolcular.AddRange([f1, f2]);
    }
}
