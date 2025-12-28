using System;
using System.Linq;
using System.Windows.Forms;
using FutbolTakimiYonetim.Core;

namespace FutbolTakimiYonetim.UI;

public partial class Form11 : Form
{
    private readonly Kullanici aktifKullanici;

    public Form11(Kullanici aktif)
    {
        aktifKullanici = aktif;
        InitializeComponent();
    }

    private void Form11_Load(object sender, EventArgs e)
    {
        if (aktifKullanici is not Baskan)
        {
            MessageBox.Show("Bu ekran sadece Başkan içindir.", "Uyarı");
            Close();
            return;
        }

        ListeYenile();
    }

    private void btnFutbolcuEkle_Click(object sender, EventArgs e)
    {
        if (aktifKullanici is not Baskan) return;

        string adSoyad = txtAdSoyad.Text?.Trim() ?? "";
        string email = txtEmail.Text?.Trim() ?? "";
        int formaNo = (int)numFormaNo.Value;
        string pozisyon = txtPozisyon.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(adSoyad))
        {
            MessageBox.Show("Ad Soyad giriniz.", "Uyarı");
            return;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            MessageBox.Show("Email giriniz.", "Uyarı");
            return;
        }

        if (string.IsNullOrWhiteSpace(pozisyon))
        {
            MessageBox.Show("Pozisyon giriniz.", "Uyarı");
            return;
        }

        // Aynı email varsa ekleme
        bool emailVar = VeriDeposu.Kullanicilar.Any(k => k.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        if (emailVar)
        {
            MessageBox.Show("Bu email ile kayıtlı kullanıcı zaten var.", "Uyarı");
            return;
        }

        Futbolcu yeniFutbolcu = new Futbolcu(adSoyad, email, formaNo, pozisyon);

        VeriDeposu.Futbolcular.Add(yeniFutbolcu);
        VeriDeposu.Kullanicilar.Add(yeniFutbolcu);

        txtAdSoyad.Clear();
        txtEmail.Clear();
        txtPozisyon.Clear();
        numFormaNo.Value = 0;

        ListeYenile();
        MessageBox.Show("Futbolcu eklendi.", "Bilgi");
    }

    private void btnFutbolcuSil_Click(object sender, EventArgs e)
    {
        if (aktifKullanici is not Baskan) return;

        Futbolcu secilen = lstFutbolcular.SelectedItem as Futbolcu;
        if (secilen == null)
        {
            MessageBox.Show("Listeden futbolcu seçiniz.", "Uyarı");
            return;
        }

        // Sözleşmesi varsa uyarı verip yine de silmek isterseniz devam edebilir
        if (secilen.Sozlesme != null)
        {
            var sonuc = MessageBox.Show(
                "Bu futbolcunun sözleşmesi var. Yine de silinsin mi?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (sonuc != DialogResult.Yes) return;

            // Sözleşmeyi depodan da kaldır
            VeriDeposu.Sozlesmeler.RemoveAll(s => s.Futbolcu.Id == secilen.Id);
        }

        VeriDeposu.Futbolcular.RemoveAll(f => f.Id == secilen.Id);
        VeriDeposu.Kullanicilar.RemoveAll(k => k.Id == secilen.Id);

        ListeYenile();
        MessageBox.Show("Futbolcu silindi.", "Bilgi");
    }

    private void ListeYenile()
    {
        lstFutbolcular.Items.Clear();
        foreach (var f in VeriDeposu.Futbolcular.OrderBy(x => x.FormaNo))
            lstFutbolcular.Items.Add(f);

        lstFutbolcular.DisplayMember = "AdSoyad";
    }
}
