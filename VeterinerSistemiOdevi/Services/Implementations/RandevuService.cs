using Microsoft.EntityFrameworkCore;
using VeterinerSistemiOdevi.Data;
using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Models.Entities;
using VeterinerSistemiOdevi.Models.Enums;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Services.Implementations
{
    public class RandevuService : IRandevuService
    {
        private readonly ApplicationDbContext _context;

        public RandevuService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<UygunSaatDto>> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih)
        {
            var sonuc = new List<UygunSaatDto>();
            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null)
                return sonuc;

            var gunBaslangic = tarih.Date;
            var gunBitis = gunBaslangic.AddDays(1);

            var veterinerler = await _context.Veterinerler
                .Include(v => v.ApplicationUser)
                .Include(v => v.Musaitlikler)
                .Include(v => v.Randevular.Where(r => r.RandevuBaslangic >= gunBaslangic
                                                     && r.RandevuBaslangic < gunBitis
                                                     && r.Durum != RandevuDurumu.Reddedildi
                                                     && r.Durum != RandevuDurumu.IptalEdildi))
                .Where(v => v.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId))
                .ToListAsync();

            foreach (var vet in veterinerler)
            {
                var gunMusaitlikleri = vet.Musaitlikler
                    .Where(m => m.Gun == tarih.DayOfWeek)
                    .OrderBy(m => m.BaslangicSaati);

                foreach (var aralik in gunMusaitlikleri)
                {
                    var imlec = aralik.BaslangicSaati;
                    var hizmetSuresi = TimeSpan.FromMinutes(hizmet.SureDakika);

                    while (imlec + hizmetSuresi <= aralik.BitisSaati)
                    {
                        var adayBaslangic = gunBaslangic.Add(imlec);
                        var adayBitis = adayBaslangic.Add(hizmetSuresi);

                        if (adayBaslangic > DateTime.Now)
                        {
                            bool cakisiyor = vet.Randevular.Any(r =>
                                r.RandevuBaslangic < adayBitis &&
                                adayBaslangic < r.RandevuBaslangic.AddMinutes(r.SureDakika));

                            if (!cakisiyor)
                            {
                                sonuc.Add(new UygunSaatDto
                                {
                                    VeterinerId = vet.Id,
                                    VeterinerAdi = vet.ApplicationUser?.AdSoyad ?? "Veteriner Hekim",
                                    UzmanlikAlani = vet.UzmanlikAlani,
                                    Tarih = gunBaslangic,
                                    BaslangicSaati = imlec.ToString(@"hh\:mm"),
                                    BitisSaati = (imlec + hizmetSuresi).ToString(@"hh\:mm")
                                });
                            }
                        }

                        imlec = imlec.Add(TimeSpan.FromMinutes(30));
                    }
                }
            }

            return sonuc;
        }

        public async Task<IslemSonucu<RandevuDetayDto>> RandevuOlusturAsync(RandevuOlusturDto dto, string sahipId)
        {
            if (dto.RandevuBaslangic <= DateTime.Now)
                return IslemSonucu<RandevuDetayDto>.Hata("Geçmiş bir tarih veya saat için randevu oluşturulamaz.");

            var hayvan = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(e => e.Id == dto.EvcilHayvanId && e.SahipId == sahipId);
            if (hayvan == null)
                return IslemSonucu<RandevuDetayDto>.Hata("Seçilen evcil hayvan bulunamadı veya size ait değil.");

            var hizmet = await _context.Hizmetler.FindAsync(dto.HizmetId);
            if (hizmet == null)
                return IslemSonucu<RandevuDetayDto>.Hata("Seçilen hizmet bulunamadı.");

            var veteriner = await _context.Veterinerler
                .Include(v => v.ApplicationUser)
                .Include(v => v.Musaitlikler)
                .Include(v => v.VeterinerHizmetler)
                .FirstOrDefaultAsync(v => v.Id == dto.VeterinerId);

            if (veteriner == null)
                return IslemSonucu<RandevuDetayDto>.Hata("Seçilen veteriner hekim bulunamadı.");

            if (!veteriner.VeterinerHizmetler.Any(vh => vh.HizmetId == dto.HizmetId))
                return IslemSonucu<RandevuDetayDto>.Hata("Seçilen veteriner hekim bu hizmeti vermemektedir.");

            var baslangicSaati = dto.RandevuBaslangic.TimeOfDay;
            var bitisSaati = baslangicSaati.Add(TimeSpan.FromMinutes(hizmet.SureDakika));

            bool musaitlikUygun = veteriner.Musaitlikler.Any(m =>
                m.Gun == dto.RandevuBaslangic.DayOfWeek &&
                baslangicSaati >= m.BaslangicSaati &&
                bitisSaati <= m.BitisSaati);

            if (!musaitlikUygun)
                return IslemSonucu<RandevuDetayDto>.Hata("Seçilen tarih ve saat, hekimin çalışma saatleri dışındadır.");

            var yeniBaslangic = dto.RandevuBaslangic;
            var yeniBitis = yeniBaslangic.AddMinutes(hizmet.SureDakika);
            var gunBaslangic = yeniBaslangic.Date;
            var gunBitis = gunBaslangic.AddDays(1);

            var mevcutRandevular = await _context.Randevular
                .Where(r => r.VeterinerId == dto.VeterinerId
                            && r.RandevuBaslangic >= gunBaslangic
                            && r.RandevuBaslangic < gunBitis
                            && r.Durum != RandevuDurumu.Reddedildi
                            && r.Durum != RandevuDurumu.IptalEdildi)
                .ToListAsync();

            var cakisan = mevcutRandevular.FirstOrDefault(r =>
                r.RandevuBaslangic < yeniBitis &&
                yeniBaslangic < r.RandevuBaslangic.AddMinutes(r.SureDakika));

            if (cakisan != null)
            {
                var cakisanBitis = cakisan.RandevuBaslangic.AddMinutes(cakisan.SureDakika);
                return IslemSonucu<RandevuDetayDto>.Hata(
                    $"Seçilen saat aralığı hekimin {cakisan.RandevuBaslangic:HH:mm} - {cakisanBitis:HH:mm} saatleri arasındaki başka bir randevusuyla çakışmaktadır.");
            }

            var randevu = new Randevu
            {
                EvcilHayvanId = hayvan.Id,
                VeterinerId = veteriner.Id,
                HizmetId = hizmet.Id,
                SahipId = sahipId,
                RandevuBaslangic = yeniBaslangic,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret,
                Durum = RandevuDurumu.Bekliyor
            };

            _context.Randevular.Add(randevu);
            await _context.SaveChangesAsync();

            var detay = new RandevuDetayDto
            {
                Id = randevu.Id,
                EvcilHayvanAdi = hayvan.Ad,
                VeterinerAdi = veteriner.ApplicationUser?.AdSoyad ?? "Veteriner Hekim",
                HizmetAdi = hizmet.Ad,
                RandevuBaslangic = randevu.RandevuBaslangic,
                SureDakika = randevu.SureDakika,
                Ucret = randevu.Ucret,
                Durum = randevu.Durum
            };

            return IslemSonucu<RandevuDetayDto>.Tamam(detay, "Randevu talebiniz oluşturuldu ve onay bekliyor.");
        }

        public async Task<List<RandevuDetayDto>> KullaniciRandevulariniGetirAsync(string sahipId)
            => await DtoyaDonustur(_context.Randevular.Where(r => r.SahipId == sahipId))
                .OrderByDescending(r => r.RandevuBaslangic)
                .ToListAsync();

        public async Task<List<RandevuDetayDto>> VeterinerRandevulariniGetirAsync(int veterinerId)
            => await DtoyaDonustur(_context.Randevular.Where(r => r.VeterinerId == veterinerId))
                .OrderByDescending(r => r.RandevuBaslangic)
                .ToListAsync();

        public async Task<List<RandevuDetayDto>> TumRandevulariGetirAsync()
            => await DtoyaDonustur(_context.Randevular)
                .OrderByDescending(r => r.RandevuBaslangic)
                .ToListAsync();

        public async Task<RandevuDetayDto?> RandevuDetayGetirAsync(int randevuId, string kullaniciId, bool adminMi, int? veterinerId)
        {
            var r = await _context.Randevular
                .Include(x => x.EvcilHayvan)
                .Include(x => x.Hizmet)
                .Include(x => x.Veteriner).ThenInclude(v => v!.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Id == randevuId);

            if (r == null) return null;

            bool yetkili = adminMi || r.SahipId == kullaniciId || (veterinerId.HasValue && r.VeterinerId == veterinerId.Value);
            if (!yetkili) return null;

            return new RandevuDetayDto
            {
                Id = r.Id,
                EvcilHayvanAdi = r.EvcilHayvan?.Ad ?? "",
                VeterinerAdi = r.Veteriner?.ApplicationUser?.AdSoyad ?? "",
                HizmetAdi = r.Hizmet?.Ad ?? "",
                RandevuBaslangic = r.RandevuBaslangic,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum,
                MuayeneNotu = r.MuayeneNotu
            };
        }

        public async Task<IslemSonucu<bool>> RandevuDurumGuncelleAsync(int randevuId, RandevuDurumu yeniDurum, string? muayeneNotu, bool adminMi, int? veterinerId)
        {
            var randevu = await _context.Randevular.FindAsync(randevuId);
            if (randevu == null)
                return IslemSonucu<bool>.Hata("Randevu bulunamadı.");

            if (!adminMi && (!veterinerId.HasValue || randevu.VeterinerId != veterinerId.Value))
                return IslemSonucu<bool>.Hata("Yalnızca kendi randevularınız üzerinde işlem yapabilirsiniz.");

            randevu.Durum = yeniDurum;
            if (!string.IsNullOrWhiteSpace(muayeneNotu))
                randevu.MuayeneNotu = muayeneNotu;

            await _context.SaveChangesAsync();
            return IslemSonucu<bool>.Tamam(true, "Randevu durumu güncellendi.");
        }

        public async Task<IslemSonucu<bool>> RandevuIptalEtAsync(int randevuId, string kullaniciId, bool adminMi)
        {
            var randevu = await _context.Randevular.FindAsync(randevuId);
            if (randevu == null)
                return IslemSonucu<bool>.Hata("İptal edilecek randevu bulunamadı.");

            if (!adminMi && randevu.SahipId != kullaniciId)
                return IslemSonucu<bool>.Hata("Bu randevuyu iptal etme yetkiniz bulunmamaktadır.");

            if (randevu.Durum != RandevuDurumu.Bekliyor)
                return IslemSonucu<bool>.Hata("Yalnızca onay bekleyen randevular iptal edilebilir.");

            if (randevu.RandevuBaslangic <= DateTime.Now)
                return IslemSonucu<bool>.Hata("Randevu zamanı geçtiği için iptal işlemi yapılamaz.");

            randevu.Durum = RandevuDurumu.IptalEdildi;
            await _context.SaveChangesAsync();

            return IslemSonucu<bool>.Tamam(true, "Randevunuz başarıyla iptal edildi.");
        }

        public async Task<List<HizmetCiroRaporDto>> HizmetCiroRaporuGetirAsync()
        {
            return await _context.Randevular
                .Include(r => r.Hizmet)
                .Where(r => r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi)
                .GroupBy(r => new { r.HizmetId, HizmetAdi = r.Hizmet != null ? r.Hizmet.Ad : "Bilinmeyen Hizmet" })
                .Select(g => new HizmetCiroRaporDto
                {
                    HizmetId = g.Key.HizmetId,
                    HizmetAdi = g.Key.HizmetAdi,
                    ToplamRandevuSayisi = g.Count(),
                    ToplamCiro = g.Sum(x => x.Ucret)
                })
                .OrderByDescending(x => x.ToplamCiro)
                .ToListAsync();
        }

        private static IQueryable<RandevuDetayDto> DtoyaDonustur(IQueryable<Randevu> sorgu)
        {
            return sorgu.Select(r => new RandevuDetayDto
            {
                Id = r.Id,
                EvcilHayvanAdi = r.EvcilHayvan != null ? r.EvcilHayvan.Ad : "",
                VeterinerAdi = r.Veteriner != null && r.Veteriner.ApplicationUser != null ? r.Veteriner.ApplicationUser.AdSoyad : "",
                HizmetAdi = r.Hizmet != null ? r.Hizmet.Ad : "",
                RandevuBaslangic = r.RandevuBaslangic,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum,
                MuayeneNotu = r.MuayeneNotu
            });
        }
    }
}