using System;
using System.Linq;
using System.Windows.Forms;
using FutbolTakimiYonetim.Core;

namespace FutbolTakimiYonetim.UI;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        txtSifre.Text = "123"; // demo: örnek kullanıcıların şifresi
    }

    private void btnGiris_Click(object sender, EventArgs e)
    {
        // Yeni başlayanlar için: email + şifre eşleşirse giriş başarılı kabul ediyoruz.
        string email = (txtEmail.Text ?? "").Trim();
        string sifre = (txtSifre.Text ?? "").Trim();

        var kullanici = VeriDeposu.Kullanicilar
            .FirstOrDefault(k => k.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && k.Sifre == sifre);

        if (kullanici == null)
        {
            MessageBox.Show("Email veya şifre hatalı.", "Uyarı");
            return;
        }

        Hide();
        new Form2(kullanici).ShowDialog(this);
        Show();
    }

    private void btnOrnekBaskan_Click(object sender, EventArgs e)
    {
        txtEmail.Text = VeriDeposu.Kullanicilar.OfType<Baskan>().First().Email;
        txtSifre.Text = "123";
    }

    private void btnOrnekAntrenor_Click(object sender, EventArgs e)
    {
        txtEmail.Text = VeriDeposu.Kullanicilar.OfType<Antrenor>().First().Email;
        txtSifre.Text = "123";
    }

    private void btnOrnekFutbolcu_Click(object sender, EventArgs e)
    {
        txtEmail.Text = VeriDeposu.Kullanicilar.OfType<Futbolcu>().First().Email;
        txtSifre.Text = "123";
    }
}
