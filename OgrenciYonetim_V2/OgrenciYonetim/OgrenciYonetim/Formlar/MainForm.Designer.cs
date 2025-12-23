namespace OgrenciYonetim.Formlar;

partial class MaimForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.menuStrip1 = new System.Windows.Forms.MenuStrip();
        this.tsmAnaMenu = new System.Windows.Forms.ToolStripMenuItem();
        this.tsmOgrenciGit = new System.Windows.Forms.ToolStripMenuItem();
        this.tsmSinifGit = new System.Windows.Forms.ToolStripMenuItem();
        this.tsmListeGit = new System.Windows.Forms.ToolStripMenuItem();
        this.tsmHepsiniYenile = new System.Windows.Forms.ToolStripMenuItem(); // YENİ

        this.pnlTop = new System.Windows.Forms.Panel();
        this.lblAdmin = new System.Windows.Forms.Label();

        this.tabControl1 = new System.Windows.Forms.TabControl();

        // --- SEKME 1: ÖĞRENCİ ---
        this.tabOgrenci = new System.Windows.Forms.TabPage();
        this.dgvOgrenciler = new System.Windows.Forms.DataGridView();
        this.pnlOgrenciUst = new System.Windows.Forms.Panel();
        this.txtAd = new System.Windows.Forms.TextBox();
        this.txtSoyad = new System.Windows.Forms.TextBox();
        this.txtNo = new System.Windows.Forms.TextBox();
        this.btnEkle = new System.Windows.Forms.Button();
        this.btnGuncelle = new System.Windows.Forms.Button();
        this.btnSil = new System.Windows.Forms.Button();
        this.lblBilgi = new System.Windows.Forms.Label();

        // --- SEKME 2: SINIF ---
        this.tabSinifIslemleri = new System.Windows.Forms.TabPage();
        this.dgvSinifAtama = new System.Windows.Forms.DataGridView();
        this.pnlSinifUst = new System.Windows.Forms.Panel();
        this.grpSinifYonetim = new System.Windows.Forms.GroupBox();
        this.txtYeniSinif = new System.Windows.Forms.TextBox();
        this.btnSinifEkle = new System.Windows.Forms.Button();
        this.lstSiniflar = new System.Windows.Forms.ListBox();
        this.btnSinifSil = new System.Windows.Forms.Button();
        this.grpSinifAtama = new System.Windows.Forms.GroupBox();
        this.lblSeciliOgrenci = new System.Windows.Forms.Label();
        this.cmbSinifAtama = new System.Windows.Forms.ComboBox();
        this.btnSinifaAta = new System.Windows.Forms.Button();

        // --- SEKME 3: GENEL LİSTE ---
        this.tabGenelListe = new System.Windows.Forms.TabPage();
        this.dgvGenelListe = new System.Windows.Forms.DataGridView();

        this.menuStrip1.SuspendLayout();
        this.pnlTop.SuspendLayout();
        this.tabControl1.SuspendLayout();
        this.tabOgrenci.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).BeginInit();
        this.pnlOgrenciUst.SuspendLayout();
        this.tabSinifIslemleri.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvSinifAtama)).BeginInit();
        this.pnlSinifUst.SuspendLayout();
        this.grpSinifYonetim.SuspendLayout();
        this.grpSinifAtama.SuspendLayout();
        this.tabGenelListe.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvGenelListe)).BeginInit();
        this.SuspendLayout();

        // 
        // menuStrip1
        // 
        this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsmAnaMenu });
        this.menuStrip1.Location = new System.Drawing.Point(0, 40);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(950, 24);
        this.menuStrip1.TabIndex = 2;
        this.menuStrip1.Text = "menuStrip1";

        // 
        // tsmAnaMenu (İŞLEMLER)
        // 
        this.tsmAnaMenu.Text = "İşlemler";
        this.tsmAnaMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmOgrenciGit,
            this.tsmSinifGit,
            this.tsmListeGit,
            new System.Windows.Forms.ToolStripSeparator(),
            this.tsmHepsiniYenile // YENİ BUTON
        });

        this.tsmOgrenciGit.Text = "Öğrenci İşlemleri";
        this.tsmOgrenciGit.Click += new System.EventHandler(this.tsmOgrenciGit_Click);

        this.tsmSinifGit.Text = "Sınıf İşlemleri";
        this.tsmSinifGit.Click += new System.EventHandler(this.tsmSinifGit_Click);

        this.tsmListeGit.Text = "Genel Liste";
        this.tsmListeGit.Click += new System.EventHandler(this.tsmListeGit_Click);

        // LİSTELERİ YENİLE BUTONU
        this.tsmHepsiniYenile.Text = "Listeleri Yenile";
        this.tsmHepsiniYenile.Click += new System.EventHandler(this.tsmHepsiniYenile_Click);

        // 
        // pnlTop
        // 
        this.pnlTop.BackColor = System.Drawing.Color.LightSteelBlue;
        this.pnlTop.Controls.Add(this.lblAdmin);
        this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTop.Height = 40;
        this.lblAdmin.AutoSize = true;
        this.lblAdmin.Location = new System.Drawing.Point(12, 9);
        this.lblAdmin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblAdmin.Text = "Kullanıcı: Admin";

        // 
        // tabControl1 (GİZLİ BAŞLIKLAR İÇİN AYARLANDI)
        // 
        this.tabControl1.Controls.Add(this.tabOgrenci);
        this.tabControl1.Controls.Add(this.tabSinifIslemleri);
        this.tabControl1.Controls.Add(this.tabGenelListe);
        this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabControl1.Location = new System.Drawing.Point(0, 64);
        // BU KISIM SEKMELERİ GİZLER
        this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
        this.tabControl1.ItemSize = new System.Drawing.Size(0, 1);
        this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;

        // --- TAB 1: ÖĞRENCİ ---
        this.tabOgrenci.Text = "Öğrenci İşlemleri";
        this.tabOgrenci.Controls.Add(this.dgvOgrenciler);
        this.tabOgrenci.Controls.Add(this.pnlOgrenciUst);

        this.pnlOgrenciUst.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlOgrenciUst.Height = 80;

        this.txtAd.PlaceholderText = "Ad";
        this.txtAd.Location = new System.Drawing.Point(10, 15);
        this.txtSoyad.PlaceholderText = "Soyad";
        this.txtSoyad.Location = new System.Drawing.Point(120, 15);
        this.txtNo.PlaceholderText = "Numara";
        this.txtNo.Location = new System.Drawing.Point(230, 15);

        this.btnEkle.Text = "Ekle";
        this.btnEkle.Location = new System.Drawing.Point(350, 14);
        this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

        this.btnGuncelle.Text = "Güncelle";
        this.btnGuncelle.Location = new System.Drawing.Point(430, 14);
        this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

        this.btnSil.Text = "Sil";
        this.btnSil.Location = new System.Drawing.Point(510, 14);
        this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

        this.lblBilgi.Text = "* Sınıf atamalarını menüdeki 'Sınıf İşlemleri'nden yapınız.";
        this.lblBilgi.ForeColor = System.Drawing.Color.Red;
        this.lblBilgi.Location = new System.Drawing.Point(10, 50);
        this.lblBilgi.AutoSize = true;

        this.pnlOgrenciUst.Controls.Add(this.txtAd);
        this.pnlOgrenciUst.Controls.Add(this.txtSoyad);
        this.pnlOgrenciUst.Controls.Add(this.txtNo);
        this.pnlOgrenciUst.Controls.Add(this.btnEkle);
        this.pnlOgrenciUst.Controls.Add(this.btnGuncelle);
        this.pnlOgrenciUst.Controls.Add(this.btnSil);
        this.pnlOgrenciUst.Controls.Add(this.lblBilgi);

        this.dgvOgrenciler.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvOgrenciler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvOgrenciler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvOgrenciler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrenciler_CellClick);

        // --- TAB 2: SINIF ---
        this.tabSinifIslemleri.Text = "Sınıf İşlemleri";
        this.tabSinifIslemleri.Controls.Add(this.dgvSinifAtama);
        this.tabSinifIslemleri.Controls.Add(this.pnlSinifUst);

        this.pnlSinifUst.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlSinifUst.Height = 180;

        // Grup: Sınıf Yönetim
        this.grpSinifYonetim.Text = "Sınıf Ekle / Sil";
        this.grpSinifYonetim.Location = new System.Drawing.Point(10, 10);
        this.grpSinifYonetim.Size = new System.Drawing.Size(300, 160);

        this.txtYeniSinif.PlaceholderText = "Yeni Sınıf Adı";
        this.txtYeniSinif.Location = new System.Drawing.Point(10, 25);
        this.btnSinifEkle.Text = "Ekle";
        this.btnSinifEkle.Location = new System.Drawing.Point(120, 24);
        this.btnSinifEkle.Click += new System.EventHandler(this.btnSinifEkle_Click);

        this.lstSiniflar.Location = new System.Drawing.Point(10, 55);
        this.lstSiniflar.Size = new System.Drawing.Size(150, 95);
        this.btnSinifSil.Text = "Sil";
        this.btnSinifSil.Location = new System.Drawing.Point(170, 55);
        this.btnSinifSil.Click += new System.EventHandler(this.btnSinifSil_Click);

        this.grpSinifYonetim.Controls.Add(this.txtYeniSinif);
        this.grpSinifYonetim.Controls.Add(this.btnSinifEkle);
        this.grpSinifYonetim.Controls.Add(this.lstSiniflar);
        this.grpSinifYonetim.Controls.Add(this.btnSinifSil);

        // Grup: Atama
        this.grpSinifAtama.Text = "Öğrenciye Sınıf Ata";
        this.grpSinifAtama.Location = new System.Drawing.Point(320, 10);
        this.grpSinifAtama.Size = new System.Drawing.Size(400, 160);

        this.lblSeciliOgrenci.Text = "Listeden öğrenci seçiniz...";
        this.lblSeciliOgrenci.Location = new System.Drawing.Point(10, 30);
        this.lblSeciliOgrenci.AutoSize = true;
        this.lblSeciliOgrenci.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.cmbSinifAtama.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbSinifAtama.Location = new System.Drawing.Point(10, 60);
        this.cmbSinifAtama.Width = 150;

        this.btnSinifaAta.Text = "Sınıfa Ata";
        this.btnSinifaAta.Location = new System.Drawing.Point(170, 59);
        this.btnSinifaAta.Click += new System.EventHandler(this.btnSinifaAta_Click);

        this.grpSinifAtama.Controls.Add(this.lblSeciliOgrenci);
        this.grpSinifAtama.Controls.Add(this.cmbSinifAtama);
        this.grpSinifAtama.Controls.Add(this.btnSinifaAta);

        this.pnlSinifUst.Controls.Add(this.grpSinifYonetim);
        this.pnlSinifUst.Controls.Add(this.grpSinifAtama);

        this.dgvSinifAtama.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvSinifAtama.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvSinifAtama.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvSinifAtama.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSinifAtama_CellClick);

        // --- TAB 3: GENEL LİSTE ---
        this.tabGenelListe.Text = "Genel Liste";
        this.tabGenelListe.Controls.Add(this.dgvGenelListe);

        this.dgvGenelListe.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvGenelListe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

        // Form
        this.ClientSize = new System.Drawing.Size(950, 600);
        this.Controls.Add(this.tabControl1);
        this.Controls.Add(this.menuStrip1);
        this.Controls.Add(this.pnlTop);
        this.Text = "Öğrenci Yönetim Sistemi";
        this.MainMenuStrip = this.menuStrip1;
        this.Load += new System.EventHandler(this.MainForm_Load);

        this.menuStrip1.ResumeLayout(false);
        this.menuStrip1.PerformLayout();
        this.pnlTop.ResumeLayout(false);
        this.pnlTop.PerformLayout();
        this.tabControl1.ResumeLayout(false);
        this.tabOgrenci.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).EndInit();
        this.pnlOgrenciUst.ResumeLayout(false);
        this.pnlOgrenciUst.PerformLayout();
        this.tabSinifIslemleri.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvSinifAtama)).EndInit();
        this.pnlSinifUst.ResumeLayout(false);
        this.grpSinifYonetim.ResumeLayout(false);
        this.grpSinifYonetim.PerformLayout();
        this.grpSinifAtama.ResumeLayout(false);
        this.grpSinifAtama.PerformLayout();
        this.tabGenelListe.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvGenelListe)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem tsmAnaMenu;
    private System.Windows.Forms.ToolStripMenuItem tsmOgrenciGit;
    private System.Windows.Forms.ToolStripMenuItem tsmSinifGit;
    private System.Windows.Forms.ToolStripMenuItem tsmListeGit;
    private System.Windows.Forms.ToolStripMenuItem tsmHepsiniYenile; // YENİ

    private System.Windows.Forms.Panel pnlTop;
    private System.Windows.Forms.Label lblAdmin;
    private System.Windows.Forms.TabControl tabControl1;

    private System.Windows.Forms.TabPage tabOgrenci;
    private System.Windows.Forms.DataGridView dgvOgrenciler;
    private System.Windows.Forms.Panel pnlOgrenciUst;
    private System.Windows.Forms.TextBox txtAd, txtSoyad, txtNo;
    private System.Windows.Forms.Button btnEkle, btnGuncelle, btnSil;
    private System.Windows.Forms.Label lblBilgi;

    private System.Windows.Forms.TabPage tabSinifIslemleri;
    private System.Windows.Forms.DataGridView dgvSinifAtama;
    private System.Windows.Forms.Panel pnlSinifUst;
    private System.Windows.Forms.GroupBox grpSinifYonetim, grpSinifAtama;
    private System.Windows.Forms.TextBox txtYeniSinif;
    private System.Windows.Forms.Button btnSinifEkle, btnSinifSil, btnSinifaAta;
    private System.Windows.Forms.ListBox lstSiniflar;
    private System.Windows.Forms.ComboBox cmbSinifAtama;
    private System.Windows.Forms.Label lblSeciliOgrenci;

    private System.Windows.Forms.TabPage tabGenelListe;
    private System.Windows.Forms.DataGridView dgvGenelListe;
}