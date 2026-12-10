using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Services.Implementations
{
    public class McpToolService : IMcpToolService
    {
        private readonly IKlinikService _klinikService;
        private readonly IEvcilHayvanService _evcilHayvanService;
        private readonly IRandevuService _randevuService;
        private readonly IConfiguration _configuration;
        private static readonly HttpClient _httpClient = new();

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public McpToolService(
            IKlinikService klinikService,
            IEvcilHayvanService evcilHayvanService,
            IRandevuService randevuService,
            IConfiguration configuration)
        {
            _klinikService = klinikService;
            _evcilHayvanService = evcilHayvanService;
            _randevuService = randevuService;
            _configuration = configuration;
        }

        public List<McpAracTanimiDto> AracTanimlariniGetir()
        {
            return new List<McpAracTanimiDto>
            {
                new()
                {
                    Name = "asi_takvimi",
                    Description = "Kullanıcının evcil hayvanının adına veya ID bilgisine göre kayıtlı aşı geçmişini ve yaklaşan doz tarihlerini getirir.",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            hayvanAdi = new { type = "string", description = "Evcil hayvanın adı (örn. Pamuk)" },
                            hayvanId = new { type = "integer", description = "Evcil hayvanın sistem ID numarası" }
                        }
                    }
                },
                new()
                {
                    Name = "uygun_saatler",
                    Description = "Seçilen hizmet ve tarih için veteriner hekimlerin müsait randevu saatlerini listeler.",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            hizmetAdi = new { type = "string", description = "Hizmet adı (örn. Genel Muayene)" },
                            hizmetId = new { type = "integer", description = "Hizmet ID numarası" },
                            tarih = new { type = "string", description = "YYYY-AA-GG formatında randevu tarihi" }
                        },
                        required = new[] { "tarih" }
                    }
                },
                new()
                {
                    Name = "randevu_olustur",
                    Description = "Evcil hayvan, hizmet, tarih ve saat bilgilerine göre çakışma kontrollü randevu oluşturur.",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            hayvanAdi = new { type = "string", description = "Evcil hayvanın adı" },
                            hizmetAdi = new { type = "string", description = "Alınacak hizmetin adı" },
                            tarih = new { type = "string", description = "YYYY-AA-GG formatında tarih" },
                            saat = new { type = "string", description = "SS:dd formatında başlangıç saati (örn. 10:00)" },
                            veterinerId = new { type = "integer", description = "İsteğe bağlı veteriner hekim ID" }
                        },
                        required = new[] { "tarih", "saat" }
                    }
                },
                new()
                {
                    Name = "hizmetler_ve_hekimler",
                    Description = "Klinikte sunulan aktif hizmetleri, ücretlerini ve görevli veteriner hekimleri listeler.",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new { }
                    }
                }
            };
        }

        public async Task<IslemSonucu<object>> AracCalistirAsync(
            string toolName,
            Dictionary<string, string>? arguments,
            string kullaniciId,
            bool adminVeyaVeterinerMi)
        {
            var args = arguments ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            switch (toolName.Trim().ToLowerInvariant())
            {
                case "hizmetler_ve_hekimler":
                {
                    var hizmetler = await _klinikService.TumHizmetleriGetirAsync();
                    var veterinerler = await _klinikService.TumVeterinerleriGetirAsync();

                    var veri = new
                    {
                        Hizmetler = hizmetler.Select(h => new
                        {
                            h.Id,
                            h.Ad,
                            h.SureDakika,
                            h.Ucret,
                            Klinik = h.Klinik?.Ad ?? "-"
                        }),
                        Veterinerler = veterinerler
                    };

                    return IslemSonucu<object>.Tamam(veri, "Klinik hizmetleri ve veteriner hekimler listelendi.");
                }

                case "asi_takvimi":
                {
                    if (args.TryGetValue("hayvanId", out var idStr) && int.TryParse(idStr, out var hayvanId))
                    {
                        var takvim = await _evcilHayvanService.HayvanAsiTakvimiGetirAsync(hayvanId, kullaniciId, adminVeyaVeterinerMi);
                        return IslemSonucu<object>.Tamam(takvim, $"{takvim.Count} adet aşı kaydı bulundu.");
                    }

                    args.TryGetValue("hayvanAdi", out var hayvanAdi);
                    if (string.IsNullOrWhiteSpace(hayvanAdi))
                    {
                        var hayvanlar = await _evcilHayvanService.KullanicininHayvanlariniGetirAsync(kullaniciId);
                        var ilkHayvan = hayvanlar.FirstOrDefault();
                        if (ilkHayvan == null)
                            return IslemSonucu<object>.Hata("Sistemde kayıtlı evcil hayvanınız bulunamadı.");

                        hayvanAdi = ilkHayvan.Ad;
                    }

                    var liste = await _evcilHayvanService.IsimleAsiTakvimiGetirAsync(hayvanAdi, kullaniciId);
                    return IslemSonucu<object>.Tamam(liste, $"{hayvanAdi} için {liste.Count} adet aşı kaydı getirildi.");
                }

                case "uygun_saatler":
                {
                    var hizmetler = await _klinikService.TumHizmetleriGetirAsync();
                    int hizmetId = 0;

                    if (args.TryGetValue("hizmetId", out var hIdStr) && int.TryParse(hIdStr, out var parsedHId))
                    {
                        hizmetId = parsedHId;
                    }
                    else if (args.TryGetValue("hizmetAdi", out var hAdi) && !string.IsNullOrWhiteSpace(hAdi))
                    {
                        var eslesen = hizmetler.FirstOrDefault(h => h.Ad.Contains(hAdi.Trim(), StringComparison.OrdinalIgnoreCase));
                        if (eslesen != null) hizmetId = eslesen.Id;
                    }

                    if (hizmetId == 0)
                        hizmetId = hizmetler.FirstOrDefault()?.Id ?? 0;

                    if (hizmetId == 0)
                        return IslemSonucu<object>.Hata("Sistemde tanımlı hizmet bulunamadı.");

                    var tarih = args.TryGetValue("tarih", out var tStr) && DateTime.TryParse(tStr, out var parsedTarih)
                        ? parsedTarih.Date
                        : DateTime.Today.AddDays(1);

                    var uygunlar = await _randevuService.UygunSaatleriGetirAsync(hizmetId, tarih);
                    return IslemSonucu<object>.Tamam(uygunlar, $"{tarih:dd.MM.yyyy} tarihi için {uygunlar.Count} uygun saat aralığı bulundu.");
                }

                case "randevu_olustur":
                {
                    var hayvanlar = await _evcilHayvanService.KullanicininHayvanlariniGetirAsync(kullaniciId);
                    if (!hayvanlar.Any())
                        return IslemSonucu<object>.Hata("Randevu oluşturmak için önce evcil hayvan kaydı eklemelisiniz.");

                    var seciliHayvan = hayvanlar.First();
                    if (args.TryGetValue("hayvanAdi", out var hAdi) && !string.IsNullOrWhiteSpace(hAdi))
                    {
                        var bulunan = hayvanlar.FirstOrDefault(e => e.Ad.Equals(hAdi.Trim(), StringComparison.OrdinalIgnoreCase));
                        if (bulunan != null) seciliHayvan = bulunan;
                    }

                    var hizmetler = await _klinikService.TumHizmetleriGetirAsync();
                    var seciliHizmet = hizmetler.FirstOrDefault();
                    if (args.TryGetValue("hizmetAdi", out var hizAdi) && !string.IsNullOrWhiteSpace(hizAdi))
                    {
                        var bulunanHiz = hizmetler.FirstOrDefault(h => h.Ad.Contains(hizAdi.Trim(), StringComparison.OrdinalIgnoreCase));
                        if (bulunanHiz != null) seciliHizmet = bulunanHiz;
                    }

                    if (seciliHizmet == null)
                        return IslemSonucu<object>.Hata("Sistemde tanımlı hizmet bulunamadı.");

                    var tarih = args.TryGetValue("tarih", out var tStr) && DateTime.TryParse(tStr, out var parsedTarih)
                        ? parsedTarih.Date
                        : DateTime.Today.AddDays(1);

                    var saat = args.TryGetValue("saat", out var sStr) && TimeSpan.TryParse(sStr, out var parsedSaat)
                        ? parsedSaat
                        : new TimeSpan(10, 0, 0);

                    int veterinerId = 0;
                    if (args.TryGetValue("veterinerId", out var vIdStr) && int.TryParse(vIdStr, out var parsedVId))
                    {
                        veterinerId = parsedVId;
                    }
                    else
                    {
                        var uygunlar = await _randevuService.UygunSaatleriGetirAsync(seciliHizmet.Id, tarih);
                        var slot = uygunlar.FirstOrDefault(u => u.BaslangicSaati == saat.ToString(@"hh\:mm"))
                                   ?? uygunlar.FirstOrDefault();

                        if (slot == null)
                            return IslemSonucu<object>.Hata($"{tarih:dd.MM.yyyy} tarihinde {seciliHizmet.Ad} hizmeti için müsait hekim bulunamadı.");

                        veterinerId = slot.VeterinerId;
                    }

                    var olusturSonuc = await _randevuService.RandevuOlusturAsync(new RandevuOlusturDto
                    {
                        EvcilHayvanId = seciliHayvan.Id,
                        HizmetId = seciliHizmet.Id,
                        VeterinerId = veterinerId,
                        RandevuBaslangic = tarih.Add(saat)
                    }, kullaniciId);

                    if (!olusturSonuc.Basarili)
                        return IslemSonucu<object>.Hata(olusturSonuc.Mesaj);

                    return IslemSonucu<object>.Tamam(olusturSonuc.Veri!, olusturSonuc.Mesaj);
                }

                default:
                    return IslemSonucu<object>.Hata($"Bilinmeyen MCP aracı: {toolName}");
            }
        }

        public async Task<AsistanSohbetYanitDto> MesajiIsleAsync(string mesaj, string kullaniciId, bool adminVeyaVeterinerMi)
        {
            if (string.IsNullOrWhiteSpace(mesaj))
            {
                return new AsistanSohbetYanitDto
                {
                    Yanit = "Lütfen sormak istediğiniz işlemi yazın. Örneğin: 'Uygun saatleri göster', 'Aşı takvimimi getir' veya 'Yarın 10:00 için randevu oluştur'."
                };
            }

            var kucukMesaj = mesaj.ToLower(new CultureInfo("tr-TR"));
            var parametreler = new Dictionary<string, string>();
            string secilenArac;

            // 1. Niyet (Intent) Analizi -> Uygun MCP Aracını Seç
            if (kucukMesaj.Contains("aşı") || kucukMesaj.Contains("asi") || kucukMesaj.Contains("doz"))
            {
                secilenArac = "asi_takvimi";
                var hayvanlar = await _evcilHayvanService.KullanicininHayvanlariniGetirAsync(kullaniciId);
                var eslesenHayvan = hayvanlar.FirstOrDefault(h => kucukMesaj.Contains(h.Ad.ToLower(new CultureInfo("tr-TR"))));
                if (eslesenHayvan != null)
                {
                    parametreler["hayvanAdi"] = eslesenHayvan.Ad;
                }
                else if (hayvanlar.Any())
                {
                    parametreler["hayvanAdi"] = hayvanlar.First().Ad;
                }
            }
            else if (kucukMesaj.Contains("randevu al") || kucukMesaj.Contains("randevu oluştur") || kucukMesaj.Contains("randevu olustur") || kucukMesaj.Contains("ayırt"))
            {
                secilenArac = "randevu_olustur";
                await OrtakParametreleriCikarAsync(kucukMesaj, kullaniciId, parametreler);
            }
            else if (kucukMesaj.Contains("uygun") || kucukMesaj.Contains("müsait") || kucukMesaj.Contains("musait") || kucukMesaj.Contains("saat"))
            {
                secilenArac = "uygun_saatler";
                await OrtakParametreleriCikarAsync(kucukMesaj, kullaniciId, parametreler);
            }
            else
            {
                secilenArac = "hizmetler_ve_hekimler";
            }

            // 2. Seçilen MCP Aracını Ortak Servis Katmanı Üzerinden Çalıştır
            var aracSonucu = await AracCalistirAsync(secilenArac, parametreler, kullaniciId, adminVeyaVeterinerMi);
            var ciktiJson = JsonSerializer.Serialize(aracSonucu, _jsonOptions);

            // 3. İsteğe Bağlı Harici LLM (OpenAI API Key tanımlıysa) ile Doğal Dil Yanıtı Zenginleştirme
            var llmYanit = await HariciLlmIleYanitUretAsync(mesaj, secilenArac, ciktiJson);
            if (!string.IsNullOrWhiteSpace(llmYanit))
            {
                return new AsistanSohbetYanitDto
                {
                    Yanit = llmYanit,
                    KullanilanArac = secilenArac,
                    AracParametreleri = parametreler,
                    AracCiktisiJson = ciktiJson
                };
            }

            // 4. Yerel Akıllı Yanıt Formatlayıcı (API Key gerektirmeden çalışır)
            var yerelYanit = YerelYanitOlustur(secilenArac, aracSonucu);

            return new AsistanSohbetYanitDto
            {
                Yanit = yerelYanit,
                KullanilanArac = secilenArac,
                AracParametreleri = parametreler,
                AracCiktisiJson = ciktiJson
            };
        }

        private async Task OrtakParametreleriCikarAsync(string kucukMesaj, string kullaniciId, Dictionary<string, string> parametreler)
        {
            var tr = new CultureInfo("tr-TR");

            // Tarih çıkarımı
            var isoMatch = Regex.Match(kucukMesaj, @"\b(20\d{2}-\d{2}-\d{2})\b");
            var trMatch = Regex.Match(kucukMesaj, @"\b(\d{2})\.(\d{2})\.(20\d{2})\b");

            if (isoMatch.Success)
            {
                parametreler["tarih"] = isoMatch.Groups[1].Value;
            }
            else if (trMatch.Success)
            {
                parametreler["tarih"] = $"{trMatch.Groups[3].Value}-{trMatch.Groups[2].Value}-{trMatch.Groups[1].Value}";
            }
            else if (kucukMesaj.Contains("bugün") || kucukMesaj.Contains("bugun"))
            {
                parametreler["tarih"] = DateTime.Today.ToString("yyyy-MM-dd");
            }
            else
            {
                parametreler["tarih"] = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
            }

            // Saat çıkarımı
            var saatMatch = Regex.Match(kucukMesaj, @"\b([01]?\d|2[0-3]):([0-5]\d)\b");
            if (saatMatch.Success)
            {
                parametreler["saat"] = $"{int.Parse(saatMatch.Groups[1].Value):D2}:{saatMatch.Groups[2].Value}";
            }

            // Hizmet eşleştirme
            var hizmetler = await _klinikService.TumHizmetleriGetirAsync();
            var eslesenHizmet = hizmetler.FirstOrDefault(h => kucukMesaj.Contains(h.Ad.ToLower(tr)));
            if (eslesenHizmet != null)
            {
                parametreler["hizmetAdi"] = eslesenHizmet.Ad;
            }
            else if (hizmetler.Any())
            {
                parametreler["hizmetAdi"] = hizmetler.First().Ad;
            }

            // Evcil hayvan eşleştirme
            var hayvanlar = await _evcilHayvanService.KullanicininHayvanlariniGetirAsync(kullaniciId);
            var eslesenHayvan = hayvanlar.FirstOrDefault(e => kucukMesaj.Contains(e.Ad.ToLower(tr)));
            if (eslesenHayvan != null)
            {
                parametreler["hayvanAdi"] = eslesenHayvan.Ad;
            }
            else if (hayvanlar.Any())
            {
                parametreler["hayvanAdi"] = hayvanlar.First().Ad;
            }
        }

        private static string YerelYanitOlustur(string aracAdi, IslemSonucu<object> sonuc)
        {
            if (!sonuc.Basarili)
                return $"İşlem tamamlanamadı: {sonuc.Mesaj}";

            switch (aracAdi)
            {
                case "asi_takvimi":
                {
                    if (sonuc.Veri is List<AsiTakvimiDto> asilar)
                    {
                        if (!asilar.Any())
                            return "Seçilen evcil hayvan için henüz kayıtlı bir aşı bulunmuyor.";

                        var satirlar = asilar.Select(a =>
                            $"- {a.AsiAdi}: Yapıldığı Tarih {a.YapildigiTarih:dd.MM.yyyy}" +
                            (a.SonrakiDozTarihi.HasValue ? $" | Sonraki Doz: {a.SonrakiDozTarihi.Value:dd.MM.yyyy}" : ""));
                        return $"Aşı takvimi kayıtları:\n{string.Join("\n", satirlar)}";
                    }
                    break;
                }

                case "uygun_saatler":
                {
                    if (sonuc.Veri is List<UygunSaatDto> saatler)
                    {
                        if (!saatler.Any())
                            return "Seçilen tarih ve hizmet için müsait çalışma saati bulunamadı. Farklı bir gün deneyebilirsiniz.";

                        var ilkOn = saatler.Take(8).Select(s =>
                            $"- {s.Tarih:dd.MM.yyyy} | {s.BaslangicSaati}-{s.BitisSaati} ({s.VeterinerAdi})");
                        return $"{sonuc.Mesaj}\n{string.Join("\n", ilkOn)}";
                    }
                    break;
                }

                case "randevu_olustur":
                {
                    if (sonuc.Veri is RandevuDetayDto r)
                    {
                        return $"Randevunuz oluşturuldu!\n" +
                               $"- Hasta: {r.EvcilHayvanAdi}\n" +
                               $"- Hizmet: {r.HizmetAdi} ({r.SureDakika} dk - {r.Ucret:C2})\n" +
                               $"- Hekim: {r.VeterinerAdi}\n" +
                               $"- Tarih/Saat: {r.RandevuBaslangic:dd.MM.yyyy HH:mm}\n" +
                               $"- Durum: {r.Durum}";
                    }
                    break;
                }
            }

            return sonuc.Mesaj;
        }

        private async Task<string?> HariciLlmIleYanitUretAsync(string kullaniciMesaji, string aracAdi, string aracJson)
        {
            var apiKey = _configuration["OpenAI:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                return null;

            try
            {
                var payload = new
                {
                    model = "gpt-4o-mini",
                    messages = new[]
                    {
                        new { role = "system", content = "Sen VetKlinik veteriner randevu asistanısın. Kullanıcının sorusunu çalıştırılan MCP aracının JSON çıktısına dayanarak kısa, net ve Türkçe yanıtla." },
                        new { role = "user", content = $"Kullanıcı mesajı: {kullaniciMesaji}\nÇalıştırılan MCP aracı: {aracAdi}\nAraç çıktısı: {aracJson}" }
                    }
                };

                using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

                using var resp = await _httpClient.SendAsync(req);
                if (!resp.IsSuccessStatusCode) return null;

                using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
                return doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();
            }
            catch
            {
                return null;
            }
        }
    }
}
