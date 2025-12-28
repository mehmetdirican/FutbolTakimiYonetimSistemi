namespace FutbolTakimiYonetim.UI;

partial class Form10
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.ListBox listBox1;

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
        this.lblTitle = new System.Windows.Forms.Label();
        this.listBox1 = new System.Windows.Forms.ListBox();
        this.SuspendLayout();
        // 
        // lblTitle
        // 
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblTitle.Location = new System.Drawing.Point(0, 0);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
        this.lblTitle.Size = new System.Drawing.Size(860, 56);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Antrenmanlar (Futbolcu)";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // listBox1
        // 
        this.listBox1.BackColor = System.Drawing.Color.FromArgb(28, 34, 48);
        this.listBox1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.listBox1.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.listBox1.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.listBox1.FormattingEnabled = true;
        this.listBox1.ItemHeight = 17;
        this.listBox1.Location = new System.Drawing.Point(0, 56);
        this.listBox1.Name = "listBox1";
        this.listBox1.Size = new System.Drawing.Size(860, 464);
        this.listBox1.TabIndex = 1;
        // 
        // Form10
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(20, 24, 33);
        this.ClientSize = new System.Drawing.Size(860, 520);
        this.Controls.Add(this.listBox1);
        this.Controls.Add(this.lblTitle);
        this.Name = "Form10";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Antrenmanlar (Futbolcu)";
        this.Load += new System.EventHandler(this.Form10_Load);
        this.ResumeLayout(false);
    }
}
