using System;
using System.Windows.Forms;
using FutbolTakimiYonetim.Core;

namespace FutbolTakimiYonetim.UI;

public partial class Form2 : Form
{
    private readonly Kullanici _aktif;

    public Form2(Kullanici aktifKullanici)
    {
        _aktif = aktifKullanici;
        InitializeComponent();
        lblYetki.Text = _aktif.YetkiOzeti(); // virtual
        MenuKur();
    }

    private void MenuKur()
    {
        // Ortak: log
        {
        };

        // Role göre görünürlük
        btnSozlesme.Visible = _aktif is Baskan;
        btnMac.Visible = _aktif is Baskan;
        btnFutbolcuYonetimi.Visible = _aktif is Baskan;

        btnAntrenman.Visible = _aktif is Antrenor;
        btnPerformans.Visible = _aktif is Antrenor;

        btnFSozlesme.Visible = _aktif is Futbolcu;
        btnFMac.Visible = _aktif is Futbolcu;
        btnFAntrenman.Visible = _aktif is Futbolcu;

        btnSozlesme.Click += (_, __) => new Form4(_aktif).ShowDialog(this);
        btnMac.Click += (_, __) => new Form5(_aktif).ShowDialog(this);
        btnFutbolcuYonetimi.Click += (_, __) => new Form11(_aktif).ShowDialog(this);

        btnAntrenman.Click += (_, __) => new Form6(_aktif).ShowDialog(this);
        btnPerformans.Click += (_, __) => new Form7(_aktif).ShowDialog(this);

        btnFSozlesme.Click += (_, __) => new Form8(_aktif).ShowDialog(this);
        btnFMac.Click += (_, __) => new Form9(_aktif).ShowDialog(this);
        btnFAntrenman.Click += (_, __) => new Form10(_aktif).ShowDialog(this);

        btnCikis.Click += (_, __) =>
        {
            Close();
        };
    }
}
