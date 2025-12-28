using System;
using System.Linq;
using System.Windows.Forms;
using FutbolTakimiYonetim.Core;

namespace FutbolTakimiYonetim.UI;

public partial class Form5 : Form
{
    private readonly Kullanici aktifKullanici;

    public Form5(Kullanici aktif)
    {
        aktifKullanici = aktif;
        InitializeComponent();
    }

    private void Form5_Load(object sender, EventArgs e)
    {
        if (aktifKullanici is not Baskan)
        {
            MessageBox.Show("Bu ekran sadece Başkan içindir.", "Uyarı");
            Close();
            return;
        }

        dtMacTarihi.Value = DateTime.Now;
        ListeYenile();
    }

    private void btnMacEkle_Click(object sender, EventArgs e)
    {
        if (aktifKullanici is not Baskan baskan) return;

        if (string.IsNullOrWhiteSpace(txtRakipTakim.Text))
        {
            MessageBox.Show("Rakip takım giriniz.", "Uyarı");
            return;
        }

        try
        {
            Mac yeniMac = baskan.MacDuzenle(dtMacTarihi.Value, txtRakipTakim.Text);
            VeriDeposu.Maclar.Add(yeniMac);
            txtRakipTakim.Clear();
            ListeYenile();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata");
        }
    }

    private void ListeYenile()
    {
        lstMaclar.Items.Clear();
        foreach (var mac in VeriDeposu.Maclar.OrderByDescending(x => x.Tarih))
            lstMaclar.Items.Add(mac.ToString());
    }
}
