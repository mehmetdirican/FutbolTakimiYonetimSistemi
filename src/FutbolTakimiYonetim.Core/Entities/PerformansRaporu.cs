namespace FutbolTakimiYonetim.Core;

public class PerformansRaporu
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime Tarih { get; init; } = DateTime.Now;

    public Futbolcu Futbolcu { get; private set; }

    private int _hiz;
    public int Hiz
    {
        get => _hiz;
        set => _hiz = (value < 0 || value > 100) ? throw new ArgumentException("Hız 0-100 olmalı.") : value;
    }

    private int _dayaniklilik;
    public int Dayaniklilik
    {
        get => _dayaniklilik;
        set => _dayaniklilik = (value < 0 || value > 100) ? throw new ArgumentException("Dayanıklılık 0-100 olmalı.") : value;
    }

    public string Yorum { get; set; } = string.Empty;

    public PerformansRaporu(Futbolcu futbolcu, int hiz, int dayaniklilik, string yorum)
    {
        Futbolcu = futbolcu ?? throw new ArgumentNullException(nameof(futbolcu));
        Hiz = hiz;
        Dayaniklilik = dayaniklilik;
        Yorum = yorum ?? string.Empty;
    }

    public override string ToString()
        => $"{Tarih:dd.MM.yyyy} | {Futbolcu.AdSoyad} | Hız:{Hiz} Day:{Dayaniklilik} | {Yorum}";
}
