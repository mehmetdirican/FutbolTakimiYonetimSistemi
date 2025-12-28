namespace FutbolTakimiYonetim.Core;

public class Antrenman
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime Tarih { get; set; }
    public TimeSpan Saat { get; set; }
    public string Program { get; set; } = string.Empty;

    public Antrenman(DateTime tarih, TimeSpan saat, string program)
    {
        Tarih = tarih;
        Saat = saat;
        Program = string.IsNullOrWhiteSpace(program) ? throw new ArgumentException("Program boş olamaz.") : program.Trim();
    }

    public override string ToString() => $"{Tarih:dd.MM.yyyy} {Saat:hh\\:mm} | {Program}";
}
