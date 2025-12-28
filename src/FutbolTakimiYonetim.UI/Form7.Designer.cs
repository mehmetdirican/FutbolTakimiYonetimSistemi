namespace FutbolTakimiYonetim.UI;

partial class Form7
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.PictureBox picIcon;

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label lblFutbolcu;
    private System.Windows.Forms.ComboBox cmbFutbolcu;
    private System.Windows.Forms.Label lblHiz;
    private System.Windows.Forms.NumericUpDown numHiz;
    private System.Windows.Forms.Label lblDay;
    private System.Windows.Forms.NumericUpDown numDayaniklilik;
    private System.Windows.Forms.Label lblYorum;
    private System.Windows.Forms.TextBox txtYorum;
    private System.Windows.Forms.Button btnRaporKaydet;
    private System.Windows.Forms.ListBox lstRaporlar;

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
        this.btnRaporKaydet = new System.Windows.Forms.Button();
        this.txtYorum = new System.Windows.Forms.TextBox();
        this.lblYorum = new System.Windows.Forms.Label();
        this.numDayaniklilik = new System.Windows.Forms.NumericUpDown();
        this.lblDay = new System.Windows.Forms.Label();
        this.numHiz = new System.Windows.Forms.NumericUpDown();
        this.lblHiz = new System.Windows.Forms.Label();
        this.cmbFutbolcu = new System.Windows.Forms.ComboBox();
        this.lblFutbolcu = new System.Windows.Forms.Label();
        this.lstRaporlar = new System.Windows.Forms.ListBox();
        this.panelTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDayaniklilik)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numHiz)).BeginInit();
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
        this.lblTitle.Text = "Performans (Antrenör)";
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
        this.panelTop.Controls.Add(this.btnRaporKaydet);
        this.panelTop.Controls.Add(this.txtYorum);
        this.panelTop.Controls.Add(this.lblYorum);
        this.panelTop.Controls.Add(this.numDayaniklilik);
        this.panelTop.Controls.Add(this.lblDay);
        this.panelTop.Controls.Add(this.numHiz);
        this.panelTop.Controls.Add(this.lblHiz);
        this.panelTop.Controls.Add(this.cmbFutbolcu);
        this.panelTop.Controls.Add(this.lblFutbolcu);
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Location = new System.Drawing.Point(0, 60);
        this.panelTop.Name = "panelTop";
        this.panelTop.Padding = new System.Windows.Forms.Padding(16);
        this.panelTop.Size = new System.Drawing.Size(920, 170);
        this.panelTop.TabIndex = 1;
        // 
        // btnRaporKaydet
        // 
        this.btnRaporKaydet.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
        this.btnRaporKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRaporKaydet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnRaporKaydet.ForeColor = System.Drawing.Color.White;
        this.btnRaporKaydet.Location = new System.Drawing.Point(90, 120);
        this.btnRaporKaydet.Name = "btnRaporKaydet";
        this.btnRaporKaydet.Size = new System.Drawing.Size(800, 34);
        this.btnRaporKaydet.TabIndex = 8;
        this.btnRaporKaydet.Text = "Rapor Kaydet";
        this.btnRaporKaydet.UseVisualStyleBackColor = false;
        this.btnRaporKaydet.Click += new System.EventHandler(this.btnRaporKaydet_Click);
        // 
        // txtYorum
        // 
        this.txtYorum.Location = new System.Drawing.Point(90, 78);
        this.txtYorum.Name = "txtYorum";
        this.txtYorum.Size = new System.Drawing.Size(800, 23);
        this.txtYorum.TabIndex = 7;
        // 
        // lblYorum
        // 
        this.lblYorum.AutoSize = true;
        this.lblYorum.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblYorum.Location = new System.Drawing.Point(16, 82);
        this.lblYorum.Name = "lblYorum";
        this.lblYorum.Size = new System.Drawing.Size(46, 15);
        this.lblYorum.TabIndex = 6;
        this.lblYorum.Text = "Yorum:";
        // 
        // numDayaniklilik
        // 
        this.numDayaniklilik.Location = new System.Drawing.Point(570, 14);
        this.numDayaniklilik.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        this.numDayaniklilik.Name = "numDayaniklilik";
        this.numDayaniklilik.Size = new System.Drawing.Size(90, 23);
        this.numDayaniklilik.TabIndex = 5;
        // 
        // lblDay
        // 
        this.lblDay.AutoSize = true;
        this.lblDay.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblDay.Location = new System.Drawing.Point(520, 18);
        this.lblDay.Name = "lblDay";
        this.lblDay.Size = new System.Drawing.Size(44, 15);
        this.lblDay.TabIndex = 4;
        this.lblDay.Text = "Dayan.:";
        // 
        // numHiz
        // 
        this.numHiz.Location = new System.Drawing.Point(410, 14);
        this.numHiz.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        this.numHiz.Name = "numHiz";
        this.numHiz.Size = new System.Drawing.Size(90, 23);
        this.numHiz.TabIndex = 3;
        // 
        // lblHiz
        // 
        this.lblHiz.AutoSize = true;
        this.lblHiz.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblHiz.Location = new System.Drawing.Point(370, 18);
        this.lblHiz.Name = "lblHiz";
        this.lblHiz.Size = new System.Drawing.Size(28, 15);
        this.lblHiz.TabIndex = 2;
        this.lblHiz.Text = "Hız:";
        // 
        // cmbFutbolcu
        // 
        this.cmbFutbolcu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbFutbolcu.FormattingEnabled = true;
        this.cmbFutbolcu.Location = new System.Drawing.Point(90, 14);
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
        // lstRaporlar
        // 
        this.lstRaporlar.BackColor = System.Drawing.Color.FromArgb(28, 34, 48);
        this.lstRaporlar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstRaporlar.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lstRaporlar.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lstRaporlar.FormattingEnabled = true;
        this.lstRaporlar.ItemHeight = 17;
        this.lstRaporlar.Location = new System.Drawing.Point(0, 226);
        this.lstRaporlar.Name = "lstRaporlar";
        this.lstRaporlar.Size = new System.Drawing.Size(920, 334);
        this.lstRaporlar.TabIndex = 2;
        // 
        // Form7
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(20, 24, 33);
        this.ClientSize = new System.Drawing.Size(920, 560);
        this.Controls.Add(this.lstRaporlar);
        this.Controls.Add(this.panelTop);
        this.Controls.Add(this.panelHeader);
        this.Name = "Form7";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Performans";
        this.Load += new System.EventHandler(this.Form7_Load);
        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDayaniklilik)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numHiz)).EndInit();
        this.panelHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
        this.ResumeLayout(false);
    }
}
