namespace FutbolTakimiYonetim.UI;

partial class Form6
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.PictureBox picIcon;

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label lblTarih;
    private System.Windows.Forms.DateTimePicker dtAntrenmanTarihi;
    private System.Windows.Forms.Label lblSaat;
    private System.Windows.Forms.MaskedTextBox mskSaat;
    private System.Windows.Forms.Label lblProgram;
    private System.Windows.Forms.TextBox txtProgram;
    private System.Windows.Forms.Button btnAntrenmanEkle;
    private System.Windows.Forms.ListBox lstAntrenmanlar;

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
        this.btnAntrenmanEkle = new System.Windows.Forms.Button();
        this.txtProgram = new System.Windows.Forms.TextBox();
        this.lblProgram = new System.Windows.Forms.Label();
        this.mskSaat = new System.Windows.Forms.MaskedTextBox();
        this.lblSaat = new System.Windows.Forms.Label();
        this.dtAntrenmanTarihi = new System.Windows.Forms.DateTimePicker();
        this.lblTarih = new System.Windows.Forms.Label();
        this.lstAntrenmanlar = new System.Windows.Forms.ListBox();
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
        this.lblTitle.Size = new System.Drawing.Size(900, 56);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Antrenman Planı (Antrenör)";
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
        this.panelTop.Controls.Add(this.btnAntrenmanEkle);
        this.panelTop.Controls.Add(this.txtProgram);
        this.panelTop.Controls.Add(this.lblProgram);
        this.panelTop.Controls.Add(this.mskSaat);
        this.panelTop.Controls.Add(this.lblSaat);
        this.panelTop.Controls.Add(this.dtAntrenmanTarihi);
        this.panelTop.Controls.Add(this.lblTarih);
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Location = new System.Drawing.Point(0, 60);
        this.panelTop.Name = "panelTop";
        this.panelTop.Padding = new System.Windows.Forms.Padding(16);
        this.panelTop.Size = new System.Drawing.Size(900, 150);
        this.panelTop.TabIndex = 1;
        // 
        // btnAntrenmanEkle
        // 
        this.btnAntrenmanEkle.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
        this.btnAntrenmanEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAntrenmanEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnAntrenmanEkle.ForeColor = System.Drawing.Color.White;
        this.btnAntrenmanEkle.Location = new System.Drawing.Point(740, 98);
        this.btnAntrenmanEkle.Name = "btnAntrenmanEkle";
        this.btnAntrenmanEkle.Size = new System.Drawing.Size(140, 34);
        this.btnAntrenmanEkle.TabIndex = 6;
        this.btnAntrenmanEkle.Text = "Antrenman Ekle";
        this.btnAntrenmanEkle.UseVisualStyleBackColor = false;
        this.btnAntrenmanEkle.Click += new System.EventHandler(this.btnAntrenmanEkle_Click);
        // 
        // txtProgram
        // 
        this.txtProgram.Location = new System.Drawing.Point(90, 104);
        this.txtProgram.Name = "txtProgram";
        this.txtProgram.Size = new System.Drawing.Size(640, 23);
        this.txtProgram.TabIndex = 5;
        // 
        // lblProgram
        // 
        this.lblProgram.AutoSize = true;
        this.lblProgram.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblProgram.Location = new System.Drawing.Point(16, 108);
        this.lblProgram.Name = "lblProgram";
        this.lblProgram.Size = new System.Drawing.Size(55, 15);
        this.lblProgram.TabIndex = 4;
        this.lblProgram.Text = "Program:";
        // 
        // mskSaat
        // 
        this.mskSaat.Location = new System.Drawing.Point(344, 14);
        this.mskSaat.Mask = "00:00";
        this.mskSaat.Name = "mskSaat";
        this.mskSaat.Size = new System.Drawing.Size(70, 23);
        this.mskSaat.TabIndex = 3;
        // 
        // lblSaat
        // 
        this.lblSaat.AutoSize = true;
        this.lblSaat.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblSaat.Location = new System.Drawing.Point(300, 18);
        this.lblSaat.Name = "lblSaat";
        this.lblSaat.Size = new System.Drawing.Size(32, 15);
        this.lblSaat.TabIndex = 2;
        this.lblSaat.Text = "Saat:";
        // 
        // dtAntrenmanTarihi
        // 
        this.dtAntrenmanTarihi.Location = new System.Drawing.Point(60, 14);
        this.dtAntrenmanTarihi.Name = "dtAntrenmanTarihi";
        this.dtAntrenmanTarihi.Size = new System.Drawing.Size(220, 23);
        this.dtAntrenmanTarihi.TabIndex = 1;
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
        // lstAntrenmanlar
        // 
        this.lstAntrenmanlar.BackColor = System.Drawing.Color.FromArgb(28, 34, 48);
        this.lstAntrenmanlar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstAntrenmanlar.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lstAntrenmanlar.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lstAntrenmanlar.FormattingEnabled = true;
        this.lstAntrenmanlar.ItemHeight = 17;
        this.lstAntrenmanlar.Location = new System.Drawing.Point(0, 206);
        this.lstAntrenmanlar.Name = "lstAntrenmanlar";
        this.lstAntrenmanlar.Size = new System.Drawing.Size(900, 334);
        this.lstAntrenmanlar.TabIndex = 2;
        // 
        // Form6
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(20, 24, 33);
        this.ClientSize = new System.Drawing.Size(900, 540);
        this.Controls.Add(this.lstAntrenmanlar);
        this.Controls.Add(this.panelTop);
        this.Controls.Add(this.panelHeader);
        this.Name = "Form6";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Antrenman Planı";
        this.Load += new System.EventHandler(this.Form6_Load);
        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        this.panelHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
        this.ResumeLayout(false);
    }
}
