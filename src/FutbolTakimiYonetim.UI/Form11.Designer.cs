namespace FutbolTakimiYonetim.UI;

partial class Form11
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.PictureBox picIcon;

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label lblAdSoyad;
    private System.Windows.Forms.TextBox txtAdSoyad;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblForma;
    private System.Windows.Forms.NumericUpDown numFormaNo;
    private System.Windows.Forms.Label lblPozisyon;
    private System.Windows.Forms.TextBox txtPozisyon;
    private System.Windows.Forms.Button btnFutbolcuEkle;
    private System.Windows.Forms.Button btnFutbolcuSil;
    private System.Windows.Forms.ListBox lstFutbolcular;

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
        this.btnFutbolcuSil = new System.Windows.Forms.Button();
        this.btnFutbolcuEkle = new System.Windows.Forms.Button();
        this.txtPozisyon = new System.Windows.Forms.TextBox();
        this.lblPozisyon = new System.Windows.Forms.Label();
        this.numFormaNo = new System.Windows.Forms.NumericUpDown();
        this.lblForma = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtAdSoyad = new System.Windows.Forms.TextBox();
        this.lblAdSoyad = new System.Windows.Forms.Label();
        this.lstFutbolcular = new System.Windows.Forms.ListBox();
        this.panelTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numFormaNo)).BeginInit();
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
        this.lblTitle.Size = new System.Drawing.Size(980, 56);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Futbolcu Yönetimi (Başkan)";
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
        this.panelTop.Controls.Add(this.btnFutbolcuSil);
        this.panelTop.Controls.Add(this.btnFutbolcuEkle);
        this.panelTop.Controls.Add(this.txtPozisyon);
        this.panelTop.Controls.Add(this.lblPozisyon);
        this.panelTop.Controls.Add(this.numFormaNo);
        this.panelTop.Controls.Add(this.lblForma);
        this.panelTop.Controls.Add(this.txtEmail);
        this.panelTop.Controls.Add(this.lblEmail);
        this.panelTop.Controls.Add(this.txtAdSoyad);
        this.panelTop.Controls.Add(this.lblAdSoyad);
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Location = new System.Drawing.Point(0, 60);
        this.panelTop.Name = "panelTop";
        this.panelTop.Padding = new System.Windows.Forms.Padding(16);
        this.panelTop.Size = new System.Drawing.Size(980, 150);
        this.panelTop.TabIndex = 1;
        // 
        // btnFutbolcuSil
        // 
        this.btnFutbolcuSil.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
        this.btnFutbolcuSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnFutbolcuSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnFutbolcuSil.ForeColor = System.Drawing.Color.White;
        this.btnFutbolcuSil.Location = new System.Drawing.Point(780, 88);
        this.btnFutbolcuSil.Name = "btnFutbolcuSil";
        this.btnFutbolcuSil.Size = new System.Drawing.Size(180, 34);
        this.btnFutbolcuSil.TabIndex = 9;
        this.btnFutbolcuSil.Text = "Seçili Futbolcuyu Sil";
        this.btnFutbolcuSil.UseVisualStyleBackColor = false;
        this.btnFutbolcuSil.Click += new System.EventHandler(this.btnFutbolcuSil_Click);
        // 
        // btnFutbolcuEkle
        // 
        this.btnFutbolcuEkle.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
        this.btnFutbolcuEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnFutbolcuEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnFutbolcuEkle.ForeColor = System.Drawing.Color.White;
        this.btnFutbolcuEkle.Location = new System.Drawing.Point(780, 48);
        this.btnFutbolcuEkle.Name = "btnFutbolcuEkle";
        this.btnFutbolcuEkle.Size = new System.Drawing.Size(180, 34);
        this.btnFutbolcuEkle.TabIndex = 8;
        this.btnFutbolcuEkle.Text = "Futbolcu Ekle";
        this.btnFutbolcuEkle.UseVisualStyleBackColor = false;
        this.btnFutbolcuEkle.Click += new System.EventHandler(this.btnFutbolcuEkle_Click);
        // 
        // txtPozisyon
        // 
        this.txtPozisyon.Location = new System.Drawing.Point(90, 94);
        this.txtPozisyon.Name = "txtPozisyon";
        this.txtPozisyon.Size = new System.Drawing.Size(660, 23);
        this.txtPozisyon.TabIndex = 7;
        // 
        // lblPozisyon
        // 
        this.lblPozisyon.AutoSize = true;
        this.lblPozisyon.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblPozisyon.Location = new System.Drawing.Point(16, 98);
        this.lblPozisyon.Name = "lblPozisyon";
        this.lblPozisyon.Size = new System.Drawing.Size(57, 15);
        this.lblPozisyon.TabIndex = 6;
        this.lblPozisyon.Text = "Pozisyon:";
        // 
        // numFormaNo
        // 
        this.numFormaNo.Location = new System.Drawing.Point(590, 18);
        this.numFormaNo.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
        this.numFormaNo.Name = "numFormaNo";
        this.numFormaNo.Size = new System.Drawing.Size(160, 23);
        this.numFormaNo.TabIndex = 5;
        // 
        // lblForma
        // 
        this.lblForma.AutoSize = true;
        this.lblForma.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblForma.Location = new System.Drawing.Point(520, 22);
        this.lblForma.Name = "lblForma";
        this.lblForma.Size = new System.Drawing.Size(64, 15);
        this.lblForma.TabIndex = 4;
        this.lblForma.Text = "Forma No:";
        // 
        // txtEmail
        // 
        this.txtEmail.Location = new System.Drawing.Point(90, 54);
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Size = new System.Drawing.Size(660, 23);
        this.txtEmail.TabIndex = 3;
        // 
        // lblEmail
        // 
        this.lblEmail.AutoSize = true;
        this.lblEmail.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblEmail.Location = new System.Drawing.Point(16, 58);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(39, 15);
        this.lblEmail.TabIndex = 2;
        this.lblEmail.Text = "Email:";
        // 
        // txtAdSoyad
        // 
        this.txtAdSoyad.Location = new System.Drawing.Point(90, 14);
        this.txtAdSoyad.Name = "txtAdSoyad";
        this.txtAdSoyad.Size = new System.Drawing.Size(410, 23);
        this.txtAdSoyad.TabIndex = 1;
        // 
        // lblAdSoyad
        // 
        this.lblAdSoyad.AutoSize = true;
        this.lblAdSoyad.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblAdSoyad.Location = new System.Drawing.Point(16, 18);
        this.lblAdSoyad.Name = "lblAdSoyad";
        this.lblAdSoyad.Size = new System.Drawing.Size(55, 15);
        this.lblAdSoyad.TabIndex = 0;
        this.lblAdSoyad.Text = "Ad Soyad:";
        // 
        // lstFutbolcular
        // 
        this.lstFutbolcular.BackColor = System.Drawing.Color.FromArgb(28, 34, 48);
        this.lstFutbolcular.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstFutbolcular.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lstFutbolcular.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lstFutbolcular.FormattingEnabled = true;
        this.lstFutbolcular.ItemHeight = 17;
        this.lstFutbolcular.Location = new System.Drawing.Point(0, 206);
        this.lstFutbolcular.Name = "lstFutbolcular";
        this.lstFutbolcular.Size = new System.Drawing.Size(980, 394);
        this.lstFutbolcular.TabIndex = 2;
        // 
        // Form11
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(20, 24, 33);
        this.ClientSize = new System.Drawing.Size(980, 600);
        this.Controls.Add(this.lstFutbolcular);
        this.Controls.Add(this.panelTop);
        this.Controls.Add(this.panelHeader);
        this.Name = "Form11";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Futbolcu Yönetimi";
        this.Load += new System.EventHandler(this.Form11_Load);
        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numFormaNo)).EndInit();
        this.panelHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
        this.ResumeLayout(false);
    }
}
