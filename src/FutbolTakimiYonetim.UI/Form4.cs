using System;
using System.Linq;
using System.Windows.Forms;
using FutbolTakimiYonetim.Core;

namespace FutbolTakimiYonetim.UI;

public partial class Form4 : Form
{
    private readonly Kullanici aktifKullanici;

    public Form4(Kullanici aktif)
    {
        aktifKullanici = aktif;
        InitializeComponent();
    }

    private void Form4_Load(object sender, EventArgs e)
    {
        if (aktifKullanici is not Baskan)
        {
            MessageBox.Show("Bu ekran sadece Başkan içindir.", "Uyarı");
            Close();
            return;
        }

        cmbFutbolcu.Items.Clear();
        foreach (var futbolcu in VeriDeposu.Futbolcular)
            cmbFutbolcu.Items.Add(futbolcu);

        cmbFutbolcu.DisplayMember = "AdSoyad";
        if (cmbFutbolcu.Items.Count > 0) cmbFutbolcu.SelectedIndex = 0;

        dtBaslangic.Value = DateTime.Today;
        dtBitis.Value = DateTime.Today.AddYears(1);

        ListeYenile();
    }

    private void btnSozlesmeOlustur_Click(object sender, EventArgs e)
    {
        if (aktifKullanici is not Baskan baskan) return;

        Futbolcu secilenFutbolcu = cmbFutbolcu.SelectedItem as Futbolcu;
        if (secilenFutbolcu == null)
        {
            MessageBox.Show("Futbolcu seçiniz.", "Uyarı");
            return;
        }

        try
        {
            Sozlesme yeniSozlesme = baskan.SozlesmeOlustur(
                secilenFutbolcu,
                dtBaslangic.Value.Date,
                dtBitis.Value.Date,
                numMaas.Value
            );

            VeriDeposu.Sozlesmeler.Add(yeniSozlesme);
            secilenFutbolcu.SozlesmeAta(yeniSozlesme);
            ListeYenile();
            MessageBox.Show("Sözleşme oluşturuldu.", "Bilgi");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata");
        }
    }

    private void ListeYenile()
    {
        lstSozlesmeler.Items.Clear();
        foreach (var sozlesme in VeriDeposu.Sozlesmeler.OrderByDescending(x => x.BaslangicTarihi))
            lstSozlesmeler.Items.Add(sozlesme.ToString());
    }
}
