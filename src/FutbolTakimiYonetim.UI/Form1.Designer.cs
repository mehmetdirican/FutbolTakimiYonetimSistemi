namespace FutbolTakimiYonetim.UI;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel panelLeft;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblApp;
    private System.Windows.Forms.Label lblInfo;

    private System.Windows.Forms.Panel panelCard;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblSifre;
    private System.Windows.Forms.TextBox txtSifre;
    private System.Windows.Forms.Button btnGiris;
    private System.Windows.Forms.Button btnOrnekBaskan;
    private System.Windows.Forms.Button btnOrnekAntrenor;
    private System.Windows.Forms.Button btnOrnekFutbolcu;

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
        this.panelLeft = new System.Windows.Forms.Panel();
        this.lblInfo = new System.Windows.Forms.Label();
        this.lblApp = new System.Windows.Forms.Label();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.panelCard = new System.Windows.Forms.Panel();
        this.btnOrnekFutbolcu = new System.Windows.Forms.Button();
        this.btnOrnekAntrenor = new System.Windows.Forms.Button();
        this.btnOrnekBaskan = new System.Windows.Forms.Button();
        this.btnGiris = new System.Windows.Forms.Button();
        this.txtSifre = new System.Windows.Forms.TextBox();
        this.lblSifre = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.lblTitle = new System.Windows.Forms.Label();
        this.panelLeft.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        this.panelCard.SuspendLayout();
        this.SuspendLayout();
        // 
        // panelLeft
        // 
        this.panelLeft.BackColor = System.Drawing.Color.FromArgb(24, 28, 40);
        this.panelLeft.Controls.Add(this.lblInfo);
        this.panelLeft.Controls.Add(this.lblApp);
        this.panelLeft.Controls.Add(this.picLogo);
        this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
        this.panelLeft.Location = new System.Drawing.Point(0, 0);
        this.panelLeft.Name = "panelLeft";
        this.panelLeft.Padding = new System.Windows.Forms.Padding(18);
        this.panelLeft.Size = new System.Drawing.Size(320, 520);
        this.panelLeft.TabIndex = 0;
        // 
        // lblInfo
        // 
        this.lblInfo.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblInfo.Location = new System.Drawing.Point(18, 150);
        this.lblInfo.Name = "lblInfo";
        this.lblInfo.Size = new System.Drawing.Size(280, 120);
        this.lblInfo.TabIndex = 2;
        this.lblInfo.Text = "• Başkan: sözleşme, maç, futbolcu\r\n• Antrenör: antrenman, performans\r\n• Futbolcu: görüntüleme";
        // 
        // lblApp
        // 
        this.lblApp.AutoSize = true;
        this.lblApp.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblApp.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblApp.Location = new System.Drawing.Point(18, 112);
        this.lblApp.Name = "lblApp";
        this.lblApp.Size = new System.Drawing.Size(258, 25);
        this.lblApp.TabIndex = 1;
        this.lblApp.Text = "Futbol Takımı Yönetimi";
        // 
        // picLogo
        // 
        this.picLogo.ImageLocation = "assets\\logo.png";
        this.picLogo.Location = new System.Drawing.Point(18, 18);
        this.picLogo.Name = "picLogo";
        this.picLogo.Size = new System.Drawing.Size(84, 84);
        this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogo.TabIndex = 0;
        this.picLogo.TabStop = false;
        // 
        // panelCard
        // 
        this.panelCard.BackColor = System.Drawing.Color.FromArgb(32, 38, 54);
        this.panelCard.Controls.Add(this.btnOrnekFutbolcu);
        this.panelCard.Controls.Add(this.btnOrnekAntrenor);
        this.panelCard.Controls.Add(this.btnOrnekBaskan);
        this.panelCard.Controls.Add(this.btnGiris);
        this.panelCard.Controls.Add(this.txtSifre);
        this.panelCard.Controls.Add(this.lblSifre);
        this.panelCard.Controls.Add(this.txtEmail);
        this.panelCard.Controls.Add(this.lblEmail);
        this.panelCard.Controls.Add(this.lblTitle);
        this.panelCard.Location = new System.Drawing.Point(360, 80);
        this.panelCard.Name = "panelCard";
        this.panelCard.Padding = new System.Windows.Forms.Padding(18);
        this.panelCard.Size = new System.Drawing.Size(520, 360);
        this.panelCard.TabIndex = 1;
        // 
        // btnOrnekFutbolcu
        // 
        this.btnOrnekFutbolcu.BackColor = System.Drawing.Color.FromArgb(156, 39, 176);
        this.btnOrnekFutbolcu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOrnekFutbolcu.ForeColor = System.Drawing.Color.White;
        this.btnOrnekFutbolcu.Location = new System.Drawing.Point(348, 260);
        this.btnOrnekFutbolcu.Name = "btnOrnekFutbolcu";
        this.btnOrnekFutbolcu.Size = new System.Drawing.Size(154, 32);
        this.btnOrnekFutbolcu.TabIndex = 8;
        this.btnOrnekFutbolcu.Text = "Örnek Futbolcu";
        this.btnOrnekFutbolcu.UseVisualStyleBackColor = false;
        this.btnOrnekFutbolcu.Click += new System.EventHandler(this.btnOrnekFutbolcu_Click);
        // 
        // btnOrnekAntrenor
        // 
        this.btnOrnekAntrenor.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
        this.btnOrnekAntrenor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOrnekAntrenor.ForeColor = System.Drawing.Color.White;
        this.btnOrnekAntrenor.Location = new System.Drawing.Point(184, 260);
        this.btnOrnekAntrenor.Name = "btnOrnekAntrenor";
        this.btnOrnekAntrenor.Size = new System.Drawing.Size(154, 32);
        this.btnOrnekAntrenor.TabIndex = 7;
        this.btnOrnekAntrenor.Text = "Örnek Antrenör";
        this.btnOrnekAntrenor.UseVisualStyleBackColor = false;
        this.btnOrnekAntrenor.Click += new System.EventHandler(this.btnOrnekAntrenor_Click);
        // 
        // btnOrnekBaskan
        // 
        this.btnOrnekBaskan.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
        this.btnOrnekBaskan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOrnekBaskan.ForeColor = System.Drawing.Color.White;
        this.btnOrnekBaskan.Location = new System.Drawing.Point(18, 260);
        this.btnOrnekBaskan.Name = "btnOrnekBaskan";
        this.btnOrnekBaskan.Size = new System.Drawing.Size(154, 32);
        this.btnOrnekBaskan.TabIndex = 6;
        this.btnOrnekBaskan.Text = "Örnek Başkan";
        this.btnOrnekBaskan.UseVisualStyleBackColor = false;
        this.btnOrnekBaskan.Click += new System.EventHandler(this.btnOrnekBaskan_Click);
        // 
        // btnGiris
        // 
        this.btnGiris.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
        this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnGiris.ForeColor = System.Drawing.Color.White;
        this.btnGiris.Location = new System.Drawing.Point(18, 200);
        this.btnGiris.Name = "btnGiris";
        this.btnGiris.Size = new System.Drawing.Size(484, 38);
        this.btnGiris.TabIndex = 5;
        this.btnGiris.Text = "Giriş Yap";
        this.btnGiris.UseVisualStyleBackColor = false;
        this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
        // 
        // txtSifre
        // 
        this.txtSifre.Location = new System.Drawing.Point(18, 152);
        this.txtSifre.Name = "txtSifre";
        this.txtSifre.PasswordChar = '●';
        this.txtSifre.Size = new System.Drawing.Size(484, 23);
        this.txtSifre.TabIndex = 4;
        // 
        // lblSifre
        // 
        this.lblSifre.AutoSize = true;
        this.lblSifre.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblSifre.Location = new System.Drawing.Point(18, 132);
        this.lblSifre.Name = "lblSifre";
        this.lblSifre.Size = new System.Drawing.Size(33, 15);
        this.lblSifre.TabIndex = 3;
        this.lblSifre.Text = "Şifre:";
        // 
        // txtEmail
        // 
        this.txtEmail.Location = new System.Drawing.Point(18, 92);
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.PlaceholderText = "ornek@kulup.com";
        this.txtEmail.Size = new System.Drawing.Size(484, 23);
        this.txtEmail.TabIndex = 2;
        // 
        // lblEmail
        // 
        this.lblEmail.AutoSize = true;
        this.lblEmail.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblEmail.Location = new System.Drawing.Point(18, 72);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(39, 15);
        this.lblEmail.TabIndex = 1;
        this.lblEmail.Text = "Email:";
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblTitle.Location = new System.Drawing.Point(18, 18);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(78, 25);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Giriş";
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(18, 20, 28);
        this.ClientSize = new System.Drawing.Size(920, 520);
        this.Controls.Add(this.panelCard);
        this.Controls.Add(this.panelLeft);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Giriş";
        this.panelLeft.ResumeLayout(false);
        this.panelLeft.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.panelCard.ResumeLayout(false);
        this.panelCard.PerformLayout();
        this.ResumeLayout(false);
    }
}
