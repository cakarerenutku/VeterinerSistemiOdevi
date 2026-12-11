* **Ad Soyad:** Eren Utku Çakar
* **Öğrenci Numarası:** B241200056
* **Ders Grubu:** A Grubu
**GitHub Bağlantısı:**  https://github.com/cakarerenutku/VeterinerSistemiOdevi

# VetKlinik - Veteriner Kliniği Randevu ve Hasta Takip Sistemi

ASP.NET Core MVC, Entity Framework Core (SQL Server), ASP.NET Core Identity, REST API ve MCP (Model Context Protocol) tabanlı Yapay Zekâ Asistanı mimarisiyle geliştirilmiş web tabanlı veteriner kliniği yönetim sistemidir.

## Temel Özellikler

* **Rol Tabanlı Yetkilendirme (ASP.NET Core Identity):**
  * **Admin:** Klinik, hizmet ve veteriner hekim tanımlama; hekimlere hizmet atama ve haftalık müsaitlik takvimi oluşturma; hizmet bazlı ciro raporlarını izleme.
  * **Veteriner:** Kendisine atanan randevuları görüntüleme, onaylama/reddetme ve muayene sonrası sağlık notu kaydetme.
  * **Üye (Hayvan Sahibi):** Evcil hayvan profili ve fotoğrafı ekleme, aşı takvimi ve yaklaşan doz takibi yapma, çakışma kontrollü randevu oluşturma.
* **IDOR Koruması:** Hayvan profilleri, aşı kayıtları ve randevu detaylarında sahip doğrulaması hem Controller hem de Business Service katmanında uygulanır.
* **Çakışma Kontrollü Randevu Motoru:** Hizmet süresine, hekimin haftalık çalışma saatlerine ve mevcut randevulara göre yalnızca müsait saat aralıkları hesaplanır.
* **Ortak Servis Katmanı & REST API:** MVC denetleyicileri ve API uçları aynı servis arayüzlerini (IKlinikService, IEvcilHayvanService, IRandevuService) kullanır ve verileri DTO modelleriyle sunar.
* **Yapay Zekâ Asistanı & MCP Araçları:** Doğal dildeki talepleri analiz ederek asi_takvimi, uygun_saatler, randevu_olustur ve hizmetler_ve_hekimler MCP araçlarını çalıştırır.

## Varsayılan Yönetici (Admin) Hesabı

| Rol | E-posta | Şifre |
| :--- | :--- | :--- |
| **Admin** | B241200056@sakarya.edu.tr | sau |

## REST API ve MCP Uçları

| Metot | Uç Nokta | Yetki | Açıklama |
| :--- | :--- | :--- | :--- |
| GET | /api/klinik/klinikler | Herkese Açık | Kayıtlı klinikleri listeler |
| GET | /api/klinik/hizmetler | Herkese Açık | Klinik ve maksimum ücrete göre hizmetleri filtreler |
| GET | /api/klinik/veterinerler | Herkese Açık | Uzmanlık ve hizmet adına göre hekimleri filtreler |
| GET | /api/klinik/uygun-saatler | Herkese Açık | Seçilen hizmet ve tarih için boş randevu slotlarını döndürür |
| GET | /api/randevu/benim | Oturum Açmış | Kullanıcının rolüne göre randevularını listeler |
| POST | /api/randevu | Üye / Admin | Çakışma kontrolü ile yeni randevu oluşturur |
| GET | /api/rapor/hizmet-ciro | Admin | LINQ gruplamalı hizmet bazlı randevu ve ciro raporu sunar |
| GET | /api/mcp/tools | Herkese Açık | Aktif MCP araçlarının JSON şemalarını döndürür |
| POST | /api/mcp/chat | Oturum Açmış | Doğal dil mesajını analiz edip ilgili MCP aracını çalıştırır |

## Kurulum ve Çalıştırma

    git clone https://github.com/cakarerenutku/VeterinerSistemiOdevi.git
    cd VeterinerSistemiOdevi/VeterinerSistemiOdevi
    dotnet ef database update
    dotnet run