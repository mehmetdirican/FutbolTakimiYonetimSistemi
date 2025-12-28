namespace FutbolTakimiYonetim.Core;

public class Mac
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime Tarih { get; set; }
    public string RakipTakim { get; set; } = string.Empty;

    public Mac(DateTime tarih, string rakipTakim)
    {
        Tarih = tarih;
        RakipTakim = string.IsNullOrWhiteSpace(rakipTakim) ? throw new ArgumentException("Rakip takım boş olamaz.") : rakipTakim.Trim();
    }

    public override string ToString() => $"{Tarih:dd.MM.yyyy HH:mm} | Rakip: {RakipTakim}";
}
