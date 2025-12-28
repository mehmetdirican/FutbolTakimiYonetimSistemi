namespace FutbolTakimiYonetim.Core;

// Log sistemi tamamen kaldırıldığı için ILoglanabilir kaldırıldı.
public abstract class Kullanici
{
    private string _adSoyad = string.Empty;
    private string _email = string.Empty;
    private string _sifre = "123"; // demo şifre

    public Guid Id { get; init; } = Guid.NewGuid();

    public string AdSoyad
    {
        get => _adSoyad;
        set => _adSoyad = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("AdSoyad boş olamaz.") : value.Trim();
    }

    public string Email
    {
        get => _email;
        set => _email = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Email boş olamaz.") : value.Trim();
    }

    // Basit bir masaüstü ödevi olduğu için şifreyi düz string olarak tutuyoruz (demo).
    public string Sifre
    {
        get => _sifre;
        set => _sifre = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Şifre boş olamaz.") : value;
    }

    public KullaniciRolu Rol { get; protected set; }

    protected Kullanici(string adSoyad, string email, KullaniciRolu rol, string sifre = "123")
    {
        AdSoyad = adSoyad;
        Email = email;
        Rol = rol;
        Sifre = sifre;
    }

    public virtual string YetkiOzeti() => $"Kullanıcı: {AdSoyad} ({Rol})";
}
