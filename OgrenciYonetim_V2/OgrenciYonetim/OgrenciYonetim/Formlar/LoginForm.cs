using OgrenciYonetim.Data;

namespace OgrenciYonetim.Formlar;

public partial class LoginForm : Form
{
    // Veritabanı bağlantı nesnesi
    private readonly AppDbContext _db = new();

    public LoginForm()
    {
        InitializeComponent();
    }

    private void btnGiris_Click(object sender, EventArgs e)
    {
        string kullaniciAdi = txtKullaniciAdi.Text.Trim();
        string sifre = txtSifre.Text.Trim();

        // Boş alan kontrolü
        if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
        {
            MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // EF Core ile kullanıcı sorgulama (Java'daki ResultSet mantığı)
        var kullanici = _db.Kullanicilar.FirstOrDefault(u => u.KullaniciAd == kullaniciAdi && u.Sifre == sifre);

        if (kullanici != null)
        {
            // Giriş Başarılı: MainForm'u aç ve kullanıcı adını gönder
            MaimForm mainForm = new MaimForm(kullanici.KullaniciAd);
            this.Hide(); // Login formunu gizle
            mainForm.ShowDialog(); // Ana formu aç
            this.Close(); // Ana form kapanınca login formunu da tamamen kapat
        }
        else
        {
            MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
