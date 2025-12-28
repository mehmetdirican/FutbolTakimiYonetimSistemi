using System;
using System.Windows.Forms;
using FutbolTakimiYonetim.Core;

namespace FutbolTakimiYonetim.UI;

public partial class Form10 : Form
{
    private readonly Kullanici _aktif;

    public Form10(Kullanici aktif)
    {
        _aktif = aktif;
        InitializeComponent();
    }

    private void Form10_Load(object sender, EventArgs e)
    {
        listBox1.Items.Clear();
        foreach (var item in VeriDeposu.Antrenmanlar)
            listBox1.Items.Add(item.ToString());
    }
}
