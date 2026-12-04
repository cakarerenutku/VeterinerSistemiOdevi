using Microsoft.EntityFrameworkCore;
using VeterinerSistemiOdevi.Data;
using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Models.Entities;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Services.Implementations
{
    public class EvcilHayvanService : IEvcilHayvanService
    {
        private readonly ApplicationDbContext _context;

        public EvcilHayvanService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EvcilHayvan>> KullanicininHayvanlariniGetirAsync(string sahipId)
            => await _context.EvcilHayvanlar
                .Include(e => e.AsiKayitlari)
                .Where(e => e.SahipId == sahipId)
                .AsNoTracking()
                .ToListAsync();

        public async Task<EvcilHayvan?> HayvanGetirAsync(int id, string kullaniciId, bool adminVeyaVeterinerMi = false)
        {
            var sorgu = _context.EvcilHayvanlar
                .Include(e => e.AsiKayitlari)
                .Include(e => e.Randevular)
                    .ThenInclude(r => r.Hizmet)
                .AsQueryable();

            if (!adminVeyaVeterinerMi)
                sorgu = sorgu.Where(e => e.SahipId == kullaniciId);

            return await sorgu.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task HayvanEkleAsync(EvcilHayvan hayvan)
        {
            _context.EvcilHayvanlar.Add(hayvan);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HayvanGuncelleAsync(EvcilHayvan hayvan, string sahipId, bool adminMi = false)
        {
            var mevcut = await _context.EvcilHayvanlar.FirstOrDefaultAsync(e => e.Id == hayvan.Id);
            if (mevcut == null || (!adminMi && mevcut.SahipId != sahipId))
                return false;

            mevcut.Ad = hayvan.Ad;
            mevcut.Tur = hayvan.Tur;
            mevcut.Irk = hayvan.Irk;
            mevcut.DogumTarihi = hayvan.DogumTarihi;
            mevcut.Kilo = hayvan.Kilo;
            if (!string.IsNullOrWhiteSpace(hayvan.FotografYolu))
                mevcut.FotografYolu = hayvan.FotografYolu;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> HayvanSilAsync(int id, string sahipId, bool adminMi = false)
        {
            var mevcut = await _context.EvcilHayvanlar.FirstOrDefaultAsync(e => e.Id == id);
            if (mevcut == null || (!adminMi && mevcut.SahipId != sahipId))
                return false;

            _context.EvcilHayvanlar.Remove(mevcut);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<AsiTakvimiDto>> HayvanAsiTakvimiGetirAsync(int hayvanId, string kullaniciId, bool adminVeyaVeterinerMi = false)
        {
            var hayvan = await HayvanGetirAsync(hayvanId, kullaniciId, adminVeyaVeterinerMi);
            if (hayvan == null)
                return new List<AsiTakvimiDto>();

            var bugun = DateTime.Today;
            return hayvan.AsiKayitlari
                .OrderByDescending(a => a.YapildigiTarih)
                .Select(a => new AsiTakvimiDto
                {
                    AsiId = a.Id,
                    EvcilHayvanAdi = hayvan.Ad,
                    AsiAdi = a.AsiAdi,
                    YapildigiTarih = a.YapildigiTarih,
                    SonrakiDozTarihi = a.SonrakiDozTarihi,
                    YaklasiyorMu = a.SonrakiDozTarihi.HasValue && a.SonrakiDozTarihi.Value >= bugun
                })
                .ToList();
        }

        public async Task<List<AsiTakvimiDto>> IsimleAsiTakvimiGetirAsync(string hayvanAdi, string sahipId)
        {
            var bugun = DateTime.Today;
            return await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .Where(a => a.EvcilHayvan != null
                            && a.EvcilHayvan.SahipId == sahipId
                            && a.EvcilHayvan.Ad.ToLower() == hayvanAdi.Trim().ToLower())
                .OrderByDescending(a => a.YapildigiTarih)
                .Select(a => new AsiTakvimiDto
                {
                    AsiId = a.Id,
                    EvcilHayvanAdi = a.EvcilHayvan!.Ad,
                    AsiAdi = a.AsiAdi,
                    YapildigiTarih = a.YapildigiTarih,
                    SonrakiDozTarihi = a.SonrakiDozTarihi,
                    YaklasiyorMu = a.SonrakiDozTarihi.HasValue && a.SonrakiDozTarihi.Value >= bugun
                })
                .ToListAsync();
        }

        public async Task<IslemSonucu<AsiKaydi>> AsiKaydiEkleAsync(AsiKaydi asi, string kullaniciId, bool adminVeyaVeterinerMi = false)
        {
            var hayvan = await _context.EvcilHayvanlar.FirstOrDefaultAsync(e => e.Id == asi.EvcilHayvanId);
            if (hayvan == null || (!adminVeyaVeterinerMi && hayvan.SahipId != kullaniciId))
                return IslemSonucu<AsiKaydi>.Hata("Bu evcil hayvan için aşı kaydı ekleme yetkiniz yok.");

            _context.AsiKayitlari.Add(asi);
            await _context.SaveChangesAsync();
            return IslemSonucu<AsiKaydi>.Tamam(asi, "Aşı kaydı eklendi.");
        }

        public async Task<bool> AsiKaydiSilAsync(int asiId, string kullaniciId, bool adminVeyaVeterinerMi = false)
        {
            var asi = await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .FirstOrDefaultAsync(a => a.Id == asiId);

            if (asi == null || (!adminVeyaVeterinerMi && asi.EvcilHayvan?.SahipId != kullaniciId))
                return false;

            _context.AsiKayitlari.Remove(asi);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}