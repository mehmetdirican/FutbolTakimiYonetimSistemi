using System;
using System.Linq;
using System.Windows.Forms;
using FutbolTakimiYonetim.Core;

namespace FutbolTakimiYonetim.UI;

public partial class Form6 : Form
{
    private readonly Kullanici aktifKullanici;

    public Form6(Kullanici aktif)
    {
        aktifKullanici = aktif;
        InitializeComponent();
    }

    private void Form6_Load(object sender, EventArgs e)
    {
        if (aktifKullanici is not Antrenor)
        {
            MessageBox.Show("Bu ekran sadece Antrenör içindir.", "Uyarı");
            Close();
            return;
        }

        dtAntrenmanTarihi.Value = DateTime.Today;
        mskSaat.Text = "18:00";
        ListeYenile();
    }

    private void btnAntrenmanEkle_Click(object sender, EventArgs e)
    {
        if (aktifKullanici is not Antrenor antrenor) return;

        if (!TimeSpan.TryParse(mskSaat.Text, out var saat))
        {
            MessageBox.Show("Saat formatı yanlış. Örn: 18:30", "Uyarı");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtProgram.Text))
        {
            MessageBox.Show("Program giriniz.", "Uyarı");
            return;
        }

        try
        {
            Antrenman yeniAntrenman = antrenor.AntrenmanPlaniOlustur(dtAntrenmanTarihi.Value.Date, saat, txtProgram.Text);
            VeriDeposu.Antrenmanlar.Add(yeniAntrenman);
            txtProgram.Clear();
            ListeYenile();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata");
        }
    }

    private void ListeYenile()
    {
        lstAntrenmanlar.Items.Clear();
        foreach (var a in VeriDeposu.Antrenmanlar.OrderByDescending(x => x.Tarih))
            lstAntrenmanlar.Items.Add(a.ToString());
    }
}
