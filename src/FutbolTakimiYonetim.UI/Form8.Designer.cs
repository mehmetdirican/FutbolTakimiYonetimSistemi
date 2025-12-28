namespace FutbolTakimiYonetim.UI;

partial class Form8
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.PictureBox picIcon;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.ListBox lstSozlesmeler;
    private System.Windows.Forms.Label lblBilgi;
    private System.Windows.Forms.Button btnKapat;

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
        this.lstSozlesmeler = new System.Windows.Forms.ListBox();
        this.lblBilgi = new System.Windows.Forms.Label();
        this.btnKapat = new System.Windows.Forms.Button();
        this.panelHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
        this.SuspendLayout();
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
        this.panelHeader.Size = new System.Drawing.Size(820, 60);
        this.panelHeader.TabIndex = 0;
        // 
        // picIcon
        // 
        this.picIcon.ImageLocation = "assets\\contract.png";
        this.picIcon.Location = new System.Drawing.Point(14, 10);
        this.picIcon.Name = "picIcon";
        this.picIcon.Size = new System.Drawing.Size(40, 40);
        this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picIcon.TabIndex = 0;
        this.picIcon.TabStop = false;
        // 
        // lblTitle
        // 
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblTitle.Location = new System.Drawing.Point(14, 10);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Padding = new System.Windows.Forms.Padding(54, 0, 0, 0);
        this.lblTitle.Size = new System.Drawing.Size(792, 40);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Sözleşmelerim";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lstSozlesmeler
        // 
        this.lstSozlesmeler.BackColor = System.Drawing.Color.FromArgb(32, 38, 54);
        this.lstSozlesmeler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lstSozlesmeler.ForeColor = System.Drawing.Color.Gainsboro;
        this.lstSozlesmeler.FormattingEnabled = true;
        this.lstSozlesmeler.ItemHeight = 15;
        this.lstSozlesmeler.Location = new System.Drawing.Point(24, 92);
        this.lstSozlesmeler.Name = "lstSozlesmeler";
        this.lstSozlesmeler.Size = new System.Drawing.Size(772, 302);
        this.lstSozlesmeler.TabIndex = 1;
        // 
        // lblBilgi
        // 
        this.lblBilgi.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblBilgi.Location = new System.Drawing.Point(24, 412);
        this.lblBilgi.Name = "lblBilgi";
        this.lblBilgi.Size = new System.Drawing.Size(560, 23);
        this.lblBilgi.TabIndex = 2;
        this.lblBilgi.Text = "";
        this.lblBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // btnKapat
        // 
        this.btnKapat.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
        this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnKapat.ForeColor = System.Drawing.Color.White;
        this.btnKapat.Location = new System.Drawing.Point(646, 408);
        this.btnKapat.Name = "btnKapat";
        this.btnKapat.Size = new System.Drawing.Size(150, 32);
        this.btnKapat.TabIndex = 3;
        this.btnKapat.Text = "Kapat";
        this.btnKapat.UseVisualStyleBackColor = false;
        this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
        // 
        // Form8
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(18, 20, 28);
        this.ClientSize = new System.Drawing.Size(820, 470);
        this.Controls.Add(this.btnKapat);
        this.Controls.Add(this.lblBilgi);
        this.Controls.Add(this.lstSozlesmeler);
        this.Controls.Add(this.panelHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "Form8";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Sözleşmelerim";
        this.panelHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
        this.ResumeLayout(false);
    }
}
