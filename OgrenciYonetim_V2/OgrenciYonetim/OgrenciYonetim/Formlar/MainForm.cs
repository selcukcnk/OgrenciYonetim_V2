using Microsoft.EntityFrameworkCore;
using OgrenciYonetim.Modeller;
using OgrenciYonetim.Data;

namespace OgrenciYonetim.Formlar;

public partial class MaimForm : Form
{
    private readonly AppDbContext _db;
    private readonly string _activeUser;
    private int _seciliOgrenciId = 0;
    private int _sinifAtamaOgrenciId = 0;

    public MaimForm(string username)
    {
        InitializeComponent();
        _db = new AppDbContext();
        _activeUser = username;
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        lblAdmin.Text = $"Kullanıcı: {_activeUser}";
        TumListeleriYenile(); // Başlangıçta hepsini yükle
    }

    // --- MENÜ VE NAVİGASYON ---

    private void tsmOgrenciGit_Click(object sender, EventArgs e)
    {
        tabControl1.SelectedTab = tabOgrenci;
        OgrenciListele(); // Sadece bu sekmeyi yenilemek yeterli
    }

    private void tsmSinifGit_Click(object sender, EventArgs e)
    {
        tabControl1.SelectedTab = tabSinifIslemleri;
        SinifVerileriniYukle();
        SinifAtamaOgrenciListele();
    }

    private void tsmListeGit_Click(object sender, EventArgs e)
    {
        tabControl1.SelectedTab = tabGenelListe;
        GenelListele();
    }

    // YENİ: Bütün listeleri tazeleyen metod
    private void tsmHepsiniYenile_Click(object sender, EventArgs e)
    {
        TumListeleriYenile();
        MessageBox.Show("Tüm veriler yenilendi.");
    }

    private void TumListeleriYenile()
    {
        OgrenciListele();
        SinifVerileriniYukle();
        SinifAtamaOgrenciListele();
        GenelListele();
    }

    // --- ÖĞRENCİ İŞLEMLERİ ---
    private void OgrenciListele()
    {
        // ChangeTracker temizleyerek taze veri çekmeyi garanti ediyoruz
        _db.ChangeTracker.Clear();

        var liste = _db.Ogrenciler
            .Select(o => new { o.Id, o.Ad, o.Soyad, o.Numara, Sinif = o.Sinif != null ? o.Sinif.SinifAdi : "Atanmadı" })
            .ToList();
        dgvOgrenciler.DataSource = liste;
        if (dgvOgrenciler.Columns["Id"] != null) dgvOgrenciler.Columns["Id"].Visible = false;
    }

    private void btnEkle_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtAd.Text)) { MessageBox.Show("Ad alanı zorunludur!"); return; }

        var yeniOgr = new Ogrenci
        {
            Ad = txtAd.Text.Trim(),
            Soyad = txtSoyad.Text.Trim(),
            Numara = txtNo.Text.Trim(),
            SinifId = null
        };

        _db.Ogrenciler.Add(yeniOgr);
        _db.SaveChanges();
        OgrenciListele();
        TemizleOgrenci();
    }

    private void btnGuncelle_Click(object sender, EventArgs e)
    {
        if (_seciliOgrenciId == 0) return;
        var o = _db.Ogrenciler.Find(_seciliOgrenciId);
        if (o != null) { o.Ad = txtAd.Text; o.Soyad = txtSoyad.Text; o.Numara = txtNo.Text; _db.SaveChanges(); OgrenciListele(); TemizleOgrenci(); }
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (_seciliOgrenciId == 0) return;
        var o = _db.Ogrenciler.Find(_seciliOgrenciId);
        if (o != null) { _db.Ogrenciler.Remove(o); _db.SaveChanges(); OgrenciListele(); TemizleOgrenci(); }
    }

    private void dgvOgrenciler_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvOgrenciler.CurrentRow != null)
        {
            _seciliOgrenciId = (int)dgvOgrenciler.CurrentRow.Cells["Id"].Value;
            txtAd.Text = dgvOgrenciler.CurrentRow.Cells["Ad"].Value?.ToString();
            txtSoyad.Text = dgvOgrenciler.CurrentRow.Cells["Soyad"].Value?.ToString();
            txtNo.Text = dgvOgrenciler.CurrentRow.Cells["Numara"].Value?.ToString();
        }
    }

    // --- SINIF İŞLEMLERİ ---
    private void SinifVerileriniYukle()
    {
        _db.ChangeTracker.Clear();
        var siniflar = _db.Siniflar.OrderBy(s => s.SinifAdi).ToList();

        lstSiniflar.DataSource = siniflar.ToList();
        lstSiniflar.DisplayMember = "SinifAdi";
        lstSiniflar.ValueMember = "Id";

        cmbSinifAtama.DataSource = siniflar.ToList();
        cmbSinifAtama.DisplayMember = "SinifAdi";
        cmbSinifAtama.ValueMember = "Id";
        cmbSinifAtama.SelectedIndex = -1;
    }

    private void SinifAtamaOgrenciListele()
    {
        _db.ChangeTracker.Clear();
        var liste = _db.Ogrenciler.Select(o => new { o.Id, o.Ad, o.Soyad, MevcutSinif = o.Sinif != null ? o.Sinif.SinifAdi : "Atanmadı" }).ToList();
        dgvSinifAtama.DataSource = liste;
        if (dgvSinifAtama.Columns["Id"] != null) dgvSinifAtama.Columns["Id"].Visible = false;
    }

    private void btnSinifEkle_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtYeniSinif.Text)) return;
        _db.Siniflar.Add(new Sinif { SinifAdi = txtYeniSinif.Text.Trim() });
        _db.SaveChanges();
        SinifVerileriniYukle();
        txtYeniSinif.Clear();
    }

    private void btnSinifSil_Click(object sender, EventArgs e)
    {
        if (lstSiniflar.SelectedValue == null) return;
        try
        {
            var sinif = _db.Siniflar.Find((int)lstSiniflar.SelectedValue);
            if (sinif != null) { _db.Siniflar.Remove(sinif); _db.SaveChanges(); SinifVerileriniYukle(); }
        }
        catch { MessageBox.Show("Öğrencisi olan sınıf silinemez!"); }
    }

    private void dgvSinifAtama_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvSinifAtama.CurrentRow != null)
        {
            _sinifAtamaOgrenciId = (int)dgvSinifAtama.CurrentRow.Cells["Id"].Value;
            lblSeciliOgrenci.Text = $"Seçili: {dgvSinifAtama.CurrentRow.Cells["Ad"].Value} {dgvSinifAtama.CurrentRow.Cells["Soyad"].Value}";
        }
    }

    private void btnSinifaAta_Click(object sender, EventArgs e)
    {
        if (_sinifAtamaOgrenciId == 0 || cmbSinifAtama.SelectedValue == null) { MessageBox.Show("Öğrenci ve Sınıf seçiniz."); return; }

        var ogr = _db.Ogrenciler.Find(_sinifAtamaOgrenciId);
        if (ogr != null)
        {
            ogr.SinifId = (int)cmbSinifAtama.SelectedValue;
            _db.SaveChanges();
            TumListeleriYenile(); // Atama yapınca her yeri güncelle
            MessageBox.Show("Sınıf atandı.");
        }
    }

    // --- GENEL LİSTE ---
    private void GenelListele()
    {
        _db.ChangeTracker.Clear();
        var liste = _db.Ogrenciler
            .Include(o => o.Sinif)
            .Select(o => new {
                o.Id,
                Ad = o.Ad,
                Soyad = o.Soyad,
                No = o.Numara,
                Sınıf = o.Sinif != null ? o.Sinif.SinifAdi : "YOK"
            }).ToList();
        dgvGenelListe.DataSource = liste;
        if (dgvGenelListe.Columns["Id"] != null) dgvGenelListe.Columns["Id"].Visible = false;
    }

    private void TemizleOgrenci() { txtAd.Clear(); txtSoyad.Clear(); txtNo.Clear(); _seciliOgrenciId = 0; }
}