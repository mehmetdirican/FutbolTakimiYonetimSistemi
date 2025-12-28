namespace FutbolTakimiYonetim.Core;

public class Sozlesme
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public Futbolcu Futbolcu { get; private set; }
    public DateTime BaslangicTarihi { get; private set; }
    public DateTime BitisTarihi { get; private set; }

    private decimal _maas;
    public decimal Maas
    {
        get => _maas;
        set => _maas = value < 0 ? throw new ArgumentException("Maaş negatif olamaz.") : value;
    }

    public bool OnaylandiMi { get; private set; }

    public Sozlesme(Futbolcu futbolcu, DateTime baslangic, DateTime bitis, decimal maas)
    {
        Futbolcu = futbolcu ?? throw new ArgumentNullException(nameof(futbolcu));
        if (bitis <= baslangic) throw new ArgumentException("Bitiş tarihi başlangıçtan sonra olmalıdır.");

        BaslangicTarihi = baslangic;
        BitisTarihi = bitis;
        Maas = maas;
        OnaylandiMi = false;
    }

    public void Onayla() => OnaylandiMi = true;

    public override string ToString()
        => $"{Futbolcu.AdSoyad} | {BaslangicTarihi:dd.MM.yyyy}-{BitisTarihi:dd.MM.yyyy} | Maaş:{Maas} | Onay:{OnaylandiMi}";
}
