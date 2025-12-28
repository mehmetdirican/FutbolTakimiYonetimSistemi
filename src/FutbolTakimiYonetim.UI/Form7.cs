using System;
using System.Linq;
using System.Windows.Forms;
using FutbolTakimiYonetim.Core;

namespace FutbolTakimiYonetim.UI;

public partial class Form7 : Form
{
    private readonly Kullanici aktifKullanici;

    public Form7(Kullanici aktif)
    {
        aktifKullanici = aktif;
        InitializeComponent();
    }

    private void Form7_Load(object sender, EventArgs e)
    {
        if (aktifKullanici is not Antrenor)
        {
            MessageBox.Show("Bu ekran sadece Antrenör içindir.", "Uyarı");
            Close();
            return;
        }

        cmbFutbolcu.Items.Clear();
        foreach (var futbolcu in VeriDeposu.Futbolcular)
            cmbFutbolcu.Items.Add(futbolcu);

        cmbFutbolcu.DisplayMember = "AdSoyad";
        if (cmbFutbolcu.Items.Count > 0) cmbFutbolcu.SelectedIndex = 0;

        ListeYenile();
    }

    private void btnRaporKaydet_Click(object sender, EventArgs e)
    {
        if (aktifKullanici is not Antrenor antrenor) return;

        Futbolcu secilenFutbolcu = cmbFutbolcu.SelectedItem as Futbolcu;
        if (secilenFutbolcu == null)
        {
            MessageBox.Show("Futbolcu seçiniz.", "Uyarı");
            return;
        }

        try
        {
            PerformansRaporu rapor = antrenor.PerformansRaporuGir(
                secilenFutbolcu,
                (int)numHiz.Value,
                (int)numDayaniklilik.Value,
                txtYorum.Text
            );

            VeriDeposu.PerformansRaporlari.Add(rapor);
            txtYorum.Clear();
            ListeYenile();
            MessageBox.Show("Rapor kaydedildi.", "Bilgi");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata");
        }
    }

    private void ListeYenile()
    {
        lstRaporlar.Items.Clear();
        foreach (var r in VeriDeposu.PerformansRaporlari.OrderByDescending(x => x.Tarih))
            lstRaporlar.Items.Add(r.ToString());
    }
}
