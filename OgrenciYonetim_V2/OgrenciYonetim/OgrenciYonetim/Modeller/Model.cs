using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OgrenciYonetim.Modeller
{
   

    public class Ogrenci
    {
        public int Id { get; set; }
        public string Ad { get; set; } = null!;
        public string Soyad { get; set; } = null!;
        public string Numara { get; set; } = null!;

        // İlişki Özellikleri
        public int? SinifId { get; set; }
        public virtual Sinif Sinif { get; set; } = null!;
    }

    public class Sinif
    {
        public int Id { get; set; }
        public string SinifAdi { get; set; } = null!;

        // Navigation Property
        public virtual ICollection<Ogrenci> Ogrenciler { get; set; } = new HashSet<Ogrenci>();
    }

    public class Kullanici
    {
        public int Id { get; set; }
        public string KullaniciAd { get; set; } = null!;
        public string Sifre { get; set; } = null!;
    }
}
