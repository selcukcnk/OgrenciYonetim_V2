namespace OgrenciYonetim.Formlar;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
        this.txtSifre = new System.Windows.Forms.TextBox();
        this.btnGiris = new System.Windows.Forms.Button();
        this.lblBaslik = new System.Windows.Forms.Label();
        this.lblUser = new System.Windows.Forms.Label();
        this.lblPass = new System.Windows.Forms.Label();
        this.SuspendLayout();

        // 
        // lblBaslik
        // 
        this.lblBaslik.AutoSize = true;
        this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this.lblBaslik.Location = new System.Drawing.Point(80, 20);
        this.lblBaslik.Text = "Öğrenci Yönetim Sistemi";

        // 
        // lblUser
        // 
        this.lblUser.Location = new System.Drawing.Point(50, 80);
        this.lblUser.Text = "Kullanıcı Adı:";

        // 
        // txtKullaniciAdi
        // 
        this.txtKullaniciAdi.Location = new System.Drawing.Point(150, 77);
        this.txtKullaniciAdi.Size = new System.Drawing.Size(150, 23);

        // 
        // lblPass
        // 
        this.lblPass.Location = new System.Drawing.Point(50, 120);
        this.lblPass.Text = "Şifre:";

        // 
        // txtSifre
        // 
        this.txtSifre.Location = new System.Drawing.Point(150, 117);
        this.txtSifre.Size = new System.Drawing.Size(150, 23);
        this.txtSifre.UseSystemPasswordChar = true; // Şifreyi gizle (*)

        // 
        // btnGiris
        // 
        this.btnGiris.BackColor = System.Drawing.Color.LightGreen;
        this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnGiris.Location = new System.Drawing.Point(150, 160);
        this.btnGiris.Size = new System.Drawing.Size(150, 35);
        this.btnGiris.Text = "GİRİŞ YAP";
        this.btnGiris.UseVisualStyleBackColor = false;
        this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);

        // 
        // LoginForm
        // 
        this.ClientSize = new System.Drawing.Size(380, 230);
        this.Controls.Add(this.lblBaslik);
        this.Controls.Add(this.lblUser);
        this.Controls.Add(this.txtKullaniciAdi);
        this.Controls.Add(this.lblPass);
        this.Controls.Add(this.txtSifre);
        this.Controls.Add(this.btnGiris);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "LoginForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Sistem Girişi";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.TextBox txtKullaniciAdi;
    private System.Windows.Forms.TextBox txtSifre;
    private System.Windows.Forms.Button btnGiris;
    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.Label lblPass;
}