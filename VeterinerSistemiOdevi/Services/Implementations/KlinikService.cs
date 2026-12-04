using Microsoft.EntityFrameworkCore;
using VeterinerSistemiOdevi.Data;
using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Models.Entities;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Services.Implementations
{
    public class KlinikService : IKlinikService
    {
        private readonly ApplicationDbContext _context;

        public KlinikService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Klinik>> TumKlinikleriGetirAsync()
            => await _context.Klinikler.AsNoTracking().ToListAsync();

        public async Task<Klinik?> KlinikGetirAsync(int id)
            => await _context.Klinikler
                .Include(k => k.Hizmetler)
                .Include(k => k.Veterinerler)
                .FirstOrDefaultAsync(k => k.Id == id);

        public async Task KlinikEkleAsync(Klinik klinik)
        {
            _context.Klinikler.Add(klinik);
            await _context.SaveChangesAsync();
        }

        public async Task KlinikGuncelleAsync(Klinik klinik)
        {
            _context.Klinikler.Update(klinik);
            await _context.SaveChangesAsync();
        }

        public async Task KlinikSilAsync(int id)
        {
            var klinik = await _context.Klinikler.FindAsync(id);
            if (klinik != null)
            {
                _context.Klinikler.Remove(klinik);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Hizmet>> TumHizmetleriGetirAsync()
            => await _context.Hizmetler.Include(h => h.Klinik).AsNoTracking().ToListAsync();

        public async Task<Hizmet?> HizmetGetirAsync(int id)
            => await _context.Hizmetler.Include(h => h.Klinik).FirstOrDefaultAsync(h => h.Id == id);

        public async Task HizmetEkleAsync(Hizmet hizmet)
        {
            _context.Hizmetler.Add(hizmet);
            await _context.SaveChangesAsync();
        }

        public async Task HizmetGuncelleAsync(Hizmet hizmet)
        {
            _context.Hizmetler.Update(hizmet);
            await _context.SaveChangesAsync();
        }

        public async Task HizmetSilAsync(int id)
        {
            var hizmet = await _context.Hizmetler.FindAsync(id);
            if (hizmet != null)
            {
                _context.Hizmetler.Remove(hizmet);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<VeterinerDto>> TumVeterinerleriGetirAsync()
        {
            return await _context.Veterinerler
                .Include(v => v.ApplicationUser)
                .Include(v => v.Klinik)
                .Include(v => v.VeterinerHizmetler)
                    .ThenInclude(vh => vh.Hizmet)
                .Select(v => new VeterinerDto
                {
                    Id = v.Id,
                    AdSoyad = v.ApplicationUser != null ? v.ApplicationUser.AdSoyad : "Belirtilmemiş",
                    UzmanlikAlani = v.UzmanlikAlani,
                    KlinikAdi = v.Klinik != null ? v.Klinik.Ad : "Belirtilmemiş",
                    VerdigiHizmetler = v.VeterinerHizmetler
                        .Where(vh => vh.Hizmet != null)
                        .Select(vh => vh.Hizmet!.Ad)
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task<Veteriner?> VeterinerGetirAsync(int id)
            => await _context.Veterinerler
                .Include(v => v.ApplicationUser)
                .Include(v => v.Klinik)
                .Include(v => v.Musaitlikler)
                .Include(v => v.VeterinerHizmetler)
                    .ThenInclude(vh => vh.Hizmet)
                .FirstOrDefaultAsync(v => v.Id == id);

        public async Task<Veteriner?> KullaniciIdIleVeterinerGetirAsync(string userId)
            => await _context.Veterinerler
                .Include(v => v.ApplicationUser)
                .FirstOrDefaultAsync(v => v.ApplicationUserId == userId);

        public async Task VeterinerHizmetleriniGuncelleAsync(int veterinerId, List<int> hizmetIdleri)
        {
            var mevcutlar = await _context.VeterinerHizmetler
                .Where(vh => vh.VeterinerId == veterinerId)
                .ToListAsync();

            _context.VeterinerHizmetler.RemoveRange(mevcutlar);

            foreach (var hizmetId in hizmetIdleri.Distinct())
            {
                _context.VeterinerHizmetler.Add(new VeterinerHizmet
                {
                    VeterinerId = veterinerId,
                    HizmetId = hizmetId
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task MusaitlikEkleAsync(VeterinerMusaitlik musaitlik)
        {
            _context.VeterinerMusaitlikler.Add(musaitlik);
            await _context.SaveChangesAsync();
        }

        public async Task MusaitlikSilAsync(int musaitlikId)
        {
            var kayit = await _context.VeterinerMusaitlikler.FindAsync(musaitlikId);
            if (kayit != null)
            {
                _context.VeterinerMusaitlikler.Remove(kayit);
                await _context.SaveChangesAsync();
            }
        }
    }
}  