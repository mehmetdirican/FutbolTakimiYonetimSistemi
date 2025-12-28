using System;
using System.Linq;
using System.Windows.Forms;
using FutbolTakimiYonetim.Core;

namespace FutbolTakimiYonetim.UI;

/// <summary>
/// Futbolcu kendi sözleşmelerini görüntüler.
/// (Bu form, Form2'deki Futbolcu menüsünden açılır.)
/// </summary>
public partial class Form8 : Form
{
    private readonly Kullanici _aktif;

    public Form8(Kullanici aktif)
    {
        InitializeComponent();
        _aktif = aktif;

        Yukle();
    }

    private void Yukle()
    {
        // Kafa karıştırmasın diye: sadece aktif kullanıcı FUTBOLCU ise onun sözleşmelerini listeliyoruz.
        if (_aktif is not Futbolcu fb)
        {
            lblBilgi.Text = "Bu ekran sadece futbolcu kullanıcılar içindir.";
            return;
        }

        var sozlesmeler = VeriDeposu.Sozlesmeler
            .Where(s => s.Futbolcu.Id == fb.Id)
            .OrderByDescending(s => s.BitisTarihi)
            .ToList();

        lstSozlesmeler.Items.Clear();

        if (sozlesmeler.Count == 0)
        {
            lblBilgi.Text = "Kayıtlı sözleşmeniz bulunamadı.";
            return;
        }

        foreach (var s in sozlesmeler)
            lstSozlesmeler.Items.Add(s);

        lblBilgi.Text = $"Toplam {sozlesmeler.Count} sözleşme bulundu.";
    }

    private void btnKapat_Click(object sender, EventArgs e)
    {
        Close();
    }
}
