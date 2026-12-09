namespace VeterinerSistemiOdevi.Models.DTOs
{
    public class KlinikApiDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string AcilisSaati { get; set; } = string.Empty;
        public string KapanisSaati { get; set; } = string.Empty;
    }

    public class HizmetApiDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string KlinikAdi { get; set; } = string.Empty;
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }
    }

    public class EvcilHayvanApiDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Tur { get; set; } = string.Empty;
        public string Irk { get; set; } = string.Empty;
        public DateTime DogumTarihi { get; set; }
        public decimal Kilo { get; set; }
        public int KayitliAsiSayisi { get; set; }
    }
}
