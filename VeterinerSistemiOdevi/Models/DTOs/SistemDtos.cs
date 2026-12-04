using VeterinerSistemiOdevi.Models.Enums;

namespace VeterinerSistemiOdevi.Models.DTOs
{
    public class IslemSonucu<T>
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; } = string.Empty;
        public T? Veri { get; set; }

        public static IslemSonucu<T> Tamam(T veri, string mesaj = "İşlem başarılı.")
            => new() { Basarili = true, Mesaj = mesaj, Veri = veri };

        public static IslemSonucu<T> Hata(string mesaj)
            => new() { Basarili = false, Mesaj = mesaj };
    }

    public class VeterinerDto
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string UzmanlikAlani { get; set; } = string.Empty;
        public string KlinikAdi { get; set; } = string.Empty;
        public List<string> VerdigiHizmetler { get; set; } = new();
    }

    public class UygunSaatDto
    {
        public int VeterinerId { get; set; }
        public string VeterinerAdi { get; set; } = string.Empty;
        public string UzmanlikAlani { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
        public string BaslangicSaati { get; set; } = string.Empty;
        public string BitisSaati { get; set; } = string.Empty;
    }

    public class AsiTakvimiDto
    {
        public int AsiId { get; set; }
        public string EvcilHayvanAdi { get; set; } = string.Empty;
        public string AsiAdi { get; set; } = string.Empty;
        public DateTime YapildigiTarih { get; set; }
        public DateTime? SonrakiDozTarihi { get; set; }
        public bool YaklasiyorMu { get; set; }
    }

    public class RandevuOlusturDto
    {
        public int EvcilHayvanId { get; set; }
        public int VeterinerId { get; set; }
        public int HizmetId { get; set; }
        public DateTime RandevuBaslangic { get; set; }
    }

    public class RandevuDetayDto
    {
        public int Id { get; set; }
        public string EvcilHayvanAdi { get; set; } = string.Empty;
        public string VeterinerAdi { get; set; } = string.Empty;
        public string HizmetAdi { get; set; } = string.Empty;
        public DateTime RandevuBaslangic { get; set; }
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }
        public RandevuDurumu Durum { get; set; }
        public string? MuayeneNotu { get; set; }
    }

    public class HizmetCiroRaporDto
    {
        public int HizmetId { get; set; }
        public string HizmetAdi { get; set; } = string.Empty;
        public int ToplamRandevuSayisi { get; set; }
        public decimal ToplamCiro { get; set; }
    }
}