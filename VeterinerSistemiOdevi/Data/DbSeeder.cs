using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerSistemiOdevi.Models.Entities;

namespace VeterinerSistemiOdevi.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await context.Database.MigrateAsync();

            // 1. Rolleri oluştur
            string[] roller = { "Admin", "Veteriner", "Uye" };
            foreach (var rol in roller)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    await roleManager.CreateAsync(new IdentityRole(rol));
                }
            }

            // 2. Ödevde istenen sabit Admin hesabını oluştur
            const string adminEmail = "B241200056@sakarya.edu.tr";
            const string adminSifre = "sau";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    AdSoyad = "Eren Utku Çakar",
                    EmailConfirmed = true
                };

                var sonuc = await userManager.CreateAsync(adminUser, adminSifre);
                if (sonuc.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
            else if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // 3. Varsayılan klinik yoksa başlangıç kliniği ekle
            if (!await context.Klinikler.AnyAsync())
            {
                context.Klinikler.Add(new Klinik
                {
                    Ad = "Sakarya Merkez Veteriner Kliniği",
                    Adres = "Serdivan / Sakarya",
                    Telefon = "0264 000 00 00",
                    AcilisSaati = new TimeSpan(9, 0, 0),
                    KapanisSaati = new TimeSpan(18, 0, 0)
                });
                await context.SaveChangesAsync();
            }
        }
    }
}