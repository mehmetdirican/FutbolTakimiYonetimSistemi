namespace FutbolTakimiYonetim.UI;

partial class Form5
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.PictureBox picIcon;

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label lblTarih;
    private System.Windows.Forms.DateTimePicker dtMacTarihi;
    private System.Windows.Forms.Label lblRakip;
    private System.Windows.Forms.TextBox txtRakipTakim;
    private System.Windows.Forms.Button btnMacEkle;
    private System.Windows.Forms.ListBox lstMaclar;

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
        this.lblTarih = new System.Windows.Forms.Label();
        this.dtMacTarihi = new System.Windows.Forms.DateTimePicker();
        this.lblRakip = new System.Windows.Forms.Label();
        this.txtRakipTakim = new System.Windows.Forms.TextBox();
        this.btnMacEkle = new System.Windows.Forms.Button();
        this.lstMaclar = new System.Windows.Forms.ListBox();
        this.panelTop.SuspendLayout();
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
        this.lblTitle.Size = new System.Drawing.Size(860, 56);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Maç Yönetimi (Başkan)";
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
        this.panelTop.Controls.Add(this.btnMacEkle);
        this.panelTop.Controls.Add(this.txtRakipTakim);
        this.panelTop.Controls.Add(this.lblRakip);
        this.panelTop.Controls.Add(this.dtMacTarihi);
        this.panelTop.Controls.Add(this.lblTarih);
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Location = new System.Drawing.Point(0, 60);
        this.panelTop.Name = "panelTop";
        this.panelTop.Padding = new System.Windows.Forms.Padding(16);
        this.panelTop.Size = new System.Drawing.Size(860, 110);
        this.panelTop.TabIndex = 1;
        // 
        // lblTarih
        // 
        this.lblTarih.AutoSize = true;
        this.lblTarih.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblTarih.Location = new System.Drawing.Point(16, 18);
        this.lblTarih.Name = "lblTarih";
        this.lblTarih.Size = new System.Drawing.Size(35, 15);
        this.lblTarih.TabIndex = 0;
        this.lblTarih.Text = "Tarih:";
        // 
        // dtMacTarihi
        // 
        this.dtMacTarihi.Location = new System.Drawing.Point(60, 14);
        this.dtMacTarihi.Name = "dtMacTarihi";
        this.dtMacTarihi.Size = new System.Drawing.Size(220, 23);
        this.dtMacTarihi.TabIndex = 1;
        // 
        // lblRakip
        // 
        this.lblRakip.AutoSize = true;
        this.lblRakip.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblRakip.Location = new System.Drawing.Point(300, 18);
        this.lblRakip.Name = "lblRakip";
        this.lblRakip.Size = new System.Drawing.Size(38, 15);
        this.lblRakip.TabIndex = 2;
        this.lblRakip.Text = "Rakip:";
        // 
        // txtRakipTakim
        // 
        this.txtRakipTakim.Location = new System.Drawing.Point(344, 14);
        this.txtRakipTakim.Name = "txtRakipTakim";
        this.txtRakipTakim.Size = new System.Drawing.Size(330, 23);
        this.txtRakipTakim.TabIndex = 3;
        // 
        // btnMacEkle
        // 
        this.btnMacEkle.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
        this.btnMacEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnMacEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnMacEkle.ForeColor = System.Drawing.Color.White;
        this.btnMacEkle.Location = new System.Drawing.Point(680, 12);
        this.btnMacEkle.Name = "btnMacEkle";
        this.btnMacEkle.Size = new System.Drawing.Size(160, 34);
        this.btnMacEkle.TabIndex = 4;
        this.btnMacEkle.Text = "Maç Ekle";
        this.btnMacEkle.UseVisualStyleBackColor = false;
        this.btnMacEkle.Click += new System.EventHandler(this.btnMacEkle_Click);
        // 
        // lstMaclar
        // 
        this.lstMaclar.BackColor = System.Drawing.Color.FromArgb(28, 34, 48);
        this.lstMaclar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstMaclar.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lstMaclar.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lstMaclar.FormattingEnabled = true;
        this.lstMaclar.ItemHeight = 17;
        this.lstMaclar.Location = new System.Drawing.Point(0, 166);
        this.lstMaclar.Name = "lstMaclar";
        this.lstMaclar.Size = new System.Drawing.Size(860, 354);
        this.lstMaclar.TabIndex = 2;
        // 
        // Form5
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(20, 24, 33);
        this.ClientSize = new System.Drawing.Size(860, 520);
        this.Controls.Add(this.lstMaclar);
        this.Controls.Add(this.panelTop);
        this.Controls.Add(this.panelHeader);
        this.Name = "Form5";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Maç Yönetimi";
        this.Load += new System.EventHandler(this.Form5_Load);
        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        this.panelHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
        this.ResumeLayout(false);
    }
}
