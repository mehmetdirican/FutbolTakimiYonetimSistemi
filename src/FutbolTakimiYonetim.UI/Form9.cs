using System;
using System.Windows.Forms;
using FutbolTakimiYonetim.Core;

namespace FutbolTakimiYonetim.UI;

public partial class Form9 : Form
{
    private readonly Kullanici _aktif;

    public Form9(Kullanici aktif)
    {
        _aktif = aktif;
        InitializeComponent();
    }

    private void Form9_Load(object sender, EventArgs e)
    {
        listBox1.Items.Clear();
        foreach (var item in VeriDeposu.Maclar)
            listBox1.Items.Add(item.ToString());
    }
}
