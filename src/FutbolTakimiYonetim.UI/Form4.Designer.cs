namespace FutbolTakimiYonetim.UI;

partial class Form4
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.PictureBox picIcon;

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label lblFutbolcu;
    private System.Windows.Forms.ComboBox cmbFutbolcu;
    private System.Windows.Forms.Label lblBas;
    private System.Windows.Forms.DateTimePicker dtBaslangic;
    private System.Windows.Forms.Label lblBit;
    private System.Windows.Forms.DateTimePicker dtBitis;
    private System.Windows.Forms.Label lblMaas;
    private System.Windows.Forms.NumericUpDown numMaas;
    private System.Windows.Forms.Button btnSozlesmeOlustur;
    private System.Windows.Forms.ListBox lstSozlesmeler;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.panelHeader = new System.Windows.Forms.Panel();
        this.picIcon = new System.Windows.Forms.PictureBox();
        this.lblTitle = new System.Windows.Forms.Label();
        this.panelTop = new System.Windows.Forms.Panel();
        this.btnSozlesmeOlustur = new System.Windows.Forms.Button();
        this.numMaas = new System.Windows.Forms.NumericUpDown();
        this.lblMaas = new System.Windows.Forms.Label();
        this.dtBitis = new System.Windows.Forms.DateTimePicker();
        this.lblBit = new System.Windows.Forms.Label();
        this.dtBaslangic = new System.Windows.Forms.DateTimePicker();
        this.lblBas = new System.Windows.Forms.Label();
        this.cmbFutbolcu = new System.Windows.Forms.ComboBox();
        this.lblFutbolcu = new System.Windows.Forms.Label();
        this.lstSozlesmeler = new System.Windows.Forms.ListBox();
        this.panelTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numMaas)).BeginInit();
        this.panelHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
        this.SuspendLayout();
        // 
        // lblTitle
        // 
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblTitle.Location = new System.Drawing.Point(0, 0);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
        this.lblTitle.Size = new System.Drawing.Size(920, 56);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Sözleşme Yönetimi (Başkan)";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // panelHeader
        // 
        this.panelHeader.BackColor = System.Drawing.Color.FromArgb(24, 28, 40);
        this.panelHeader.Controls.Add(this.lblTitle);
        this.panelHeader.Controls.Add(this.picIcon);
        this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelHeader.Location = new System.Drawing.Point(0, 0);
        this.panelHeader.Name = "panelHeader";
        this.panelHeader.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
        this.panelHeader.Size = new System.Drawing.Size(this.ClientSize.Width, 60);
        this.panelHeader.TabIndex = 0;
        // 
        // picIcon
        // 
        this.picIcon.ImageLocation = "assets\\logo.png";
        this.picIcon.Location = new System.Drawing.Point(14, 10);
        this.picIcon.Name = "picIcon";
        this.picIcon.Size = new System.Drawing.Size(40, 40);
        this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picIcon.TabIndex = 99;
        this.picIcon.TabStop = false;
        // 
        // panelTop
        // 
        this.panelTop.Controls.Add(this.btnSozlesmeOlustur);
        this.panelTop.Controls.Add(this.numMaas);
        this.panelTop.Controls.Add(this.lblMaas);
        this.panelTop.Controls.Add(this.dtBitis);
        this.panelTop.Controls.Add(this.lblBit);
        this.panelTop.Controls.Add(this.dtBaslangic);
        this.panelTop.Controls.Add(this.lblBas);
        this.panelTop.Controls.Add(this.cmbFutbolcu);
        this.panelTop.Controls.Add(this.lblFutbolcu);
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Location = new System.Drawing.Point(0, 60);
        this.panelTop.Name = "panelTop";
        this.panelTop.Padding = new System.Windows.Forms.Padding(16);
        this.panelTop.Size = new System.Drawing.Size(920, 140);
        this.panelTop.TabIndex = 1;
        // 
        // btnSozlesmeOlustur
        // 
        this.btnSozlesmeOlustur.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
        this.btnSozlesmeOlustur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSozlesmeOlustur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnSozlesmeOlustur.ForeColor = System.Drawing.Color.White;
        this.btnSozlesmeOlustur.Location = new System.Drawing.Point(360, 54);
        this.btnSozlesmeOlustur.Name = "btnSozlesmeOlustur";
        this.btnSozlesmeOlustur.Size = new System.Drawing.Size(535, 34);
        this.btnSozlesmeOlustur.TabIndex = 8;
        this.btnSozlesmeOlustur.Text = "Sözleşme Oluştur";
        this.btnSozlesmeOlustur.UseVisualStyleBackColor = false;
        this.btnSozlesmeOlustur.Click += new System.EventHandler(this.btnSozlesmeOlustur_Click);
        // 
        // numMaas
        // 
        this.numMaas.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
        this.numMaas.Location = new System.Drawing.Point(80, 58);
        this.numMaas.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
        this.numMaas.Name = "numMaas";
        this.numMaas.Size = new System.Drawing.Size(260, 23);
        this.numMaas.TabIndex = 7;
        // 
        // lblMaas
        // 
        this.lblMaas.AutoSize = true;
        this.lblMaas.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblMaas.Location = new System.Drawing.Point(16, 62);
        this.lblMaas.Name = "lblMaas";
        this.lblMaas.Size = new System.Drawing.Size(39, 15);
        this.lblMaas.TabIndex = 6;
        this.lblMaas.Text = "Maaş:";
        // 
        // dtBitis
        // 
        this.dtBitis.Location = new System.Drawing.Point(655, 14);
        this.dtBitis.Name = "dtBitis";
        this.dtBitis.Size = new System.Drawing.Size(240, 23);
        this.dtBitis.TabIndex = 5;
        // 
        // lblBit
        // 
        this.lblBit.AutoSize = true;
        this.lblBit.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblBit.Location = new System.Drawing.Point(616, 18);
        this.lblBit.Name = "lblBit";
        this.lblBit.Size = new System.Drawing.Size(33, 15);
        this.lblBit.TabIndex = 4;
        this.lblBit.Text = "Bitiş:";
        // 
        // dtBaslangic
        // 
        this.dtBaslangic.Location = new System.Drawing.Point(426, 14);
        this.dtBaslangic.Name = "dtBaslangic";
        this.dtBaslangic.Size = new System.Drawing.Size(170, 23);
        this.dtBaslangic.TabIndex = 3;
        // 
        // lblBas
        // 
        this.lblBas.AutoSize = true;
        this.lblBas.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblBas.Location = new System.Drawing.Point(360, 18);
        this.lblBas.Name = "lblBas";
        this.lblBas.Size = new System.Drawing.Size(60, 15);
        this.lblBas.TabIndex = 2;
        this.lblBas.Text = "Başlangıç:";
        // 
        // cmbFutbolcu
        // 
        this.cmbFutbolcu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbFutbolcu.FormattingEnabled = true;
        this.cmbFutbolcu.Location = new System.Drawing.Point(80, 14);
        this.cmbFutbolcu.Name = "cmbFutbolcu";
        this.cmbFutbolcu.Size = new System.Drawing.Size(260, 23);
        this.cmbFutbolcu.TabIndex = 1;
        // 
        // lblFutbolcu
        // 
        this.lblFutbolcu.AutoSize = true;
        this.lblFutbolcu.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblFutbolcu.Location = new System.Drawing.Point(16, 18);
        this.lblFutbolcu.Name = "lblFutbolcu";
        this.lblFutbolcu.Size = new System.Drawing.Size(56, 15);
        this.lblFutbolcu.TabIndex = 0;
        this.lblFutbolcu.Text = "Futbolcu:";
        // 
        // lstSozlesmeler
        // 
        this.lstSozlesmeler.BackColor = System.Drawing.Color.FromArgb(28, 34, 48);
        this.lstSozlesmeler.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstSozlesmeler.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lstSozlesmeler.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lstSozlesmeler.FormattingEnabled = true;
        this.lstSozlesmeler.ItemHeight = 17;
        this.lstSozlesmeler.Location = new System.Drawing.Point(0, 196);
        this.lstSozlesmeler.Name = "lstSozlesmeler";
        this.lstSozlesmeler.Size = new System.Drawing.Size(920, 364);
        this.lstSozlesmeler.TabIndex = 2;
        // 
        // Form4
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(20, 24, 33);
        this.ClientSize = new System.Drawing.Size(920, 560);
        this.Controls.Add(this.lstSozlesmeler);
        this.Controls.Add(this.panelTop);
        this.Controls.Add(this.panelHeader);
        this.Name = "Form4";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Sözleşme Yönetimi";
        this.Load += new System.EventHandler(this.Form4_Load);
        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numMaas)).EndInit();
        this.panelHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
        this.ResumeLayout(false);
    }
}
