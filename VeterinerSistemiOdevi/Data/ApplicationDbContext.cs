using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerSistemiOdevi.Models.Entities;

namespace VeterinerSistemiOdevi.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Klinik> Klinikler => Set<Klinik>();
        public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
        public DbSet<Veteriner> Veterinerler => Set<Veteriner>();
        public DbSet<VeterinerHizmet> VeterinerHizmetler => Set<VeterinerHizmet>();
        public DbSet<VeterinerMusaitlik> VeterinerMusaitlikler => Set<VeterinerMusaitlik>();
        public DbSet<EvcilHayvan> EvcilHayvanlar => Set<EvcilHayvan>();
        public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
        public DbSet<Randevu> Randevular => Set<Randevu>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<VeterinerHizmet>()
                .HasKey(vh => new { vh.VeterinerId, vh.HizmetId });

            builder.Entity<VeterinerHizmet>()
                .HasOne(vh => vh.Veteriner)
                .WithMany(v => v.VeterinerHizmetler)
                .HasForeignKey(vh => vh.VeterinerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<VeterinerHizmet>()
                .HasOne(vh => vh.Hizmet)
                .WithMany(h => h.VeterinerHizmetler)
                .HasForeignKey(vh => vh.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Veteriner>()
                .HasOne(v => v.ApplicationUser)
                .WithOne(u => u.VeterinerProfili)
                .HasForeignKey<Veteriner>(v => v.ApplicationUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EvcilHayvan>()
                .HasOne(e => e.Sahip)
                .WithMany(u => u.EvcilHayvanlar)
                .HasForeignKey(e => e.SahipId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Randevu>()
                .HasOne(r => r.EvcilHayvan)
                .WithMany(e => e.Randevular)
                .HasForeignKey(r => r.EvcilHayvanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Randevu>()
                .HasOne(r => r.Veteriner)
                .WithMany(v => v.Randevular)
                .HasForeignKey(r => r.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Randevu>()
                .HasOne(r => r.Hizmet)
                .WithMany(h => h.Randevular)
                .HasForeignKey(r => r.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Randevu>()
                .HasOne(r => r.Sahip)
                .WithMany(u => u.Randevular)
                .HasForeignKey(r => r.SahipId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}