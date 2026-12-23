using System.Net.Http.Json;
using Api.Data;
using Api.Dtos;
using Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/demirbaslar")]
[Authorize]
public class DemirbaslarController : ControllerBase
{
    private readonly AppDbContext _db;
    private static readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(2) };

    public DemirbaslarController(AppDbContext db)
    {
        _db = db;
    }

    private static async Task BildirimGonderAsync(string baslik, string mesaj, string tip = "info")
    {
        try
        {
            await _http.PostAsJsonAsync("http://localhost:4000/notify", new { baslik, mesaj, tip });
        }
        catch
        {
            // notify-server kapalıysa API işlemi yine de tamamlansın
        }
    }

    // Arama, filtreleme ve sayfalama: /api/demirbaslar?arama=laptop&durum=Depoda&sayfa=1&boyut=10
    [HttpGet]
    public async Task<IActionResult> Listele(string? arama, string? durum, int sayfa = 1, int boyut = 10)
    {
        if (sayfa < 1) sayfa = 1;
        if (boyut < 1) boyut = 10;
        if (boyut > 50) boyut = 50;

        var sorgu = _db.Demirbaslar.AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
            sorgu = sorgu.Where(d => d.Ad.Contains(arama) || d.SeriNo.Contains(arama) || d.Kategori.Contains(arama));

        if (!string.IsNullOrWhiteSpace(durum))
            sorgu = sorgu.Where(d => d.Durum == durum);

        var toplam = await sorgu.CountAsync();

        var veri = await sorgu
            .OrderBy(d => d.Id)
            .Skip((sayfa - 1) * boyut)
            .Take(boyut)
            .Select(d => new { d.Id, d.Ad, d.SeriNo, d.Kategori, d.Durum, d.BirimId, BirimAd = d.Birim!.Ad })
            .ToListAsync();

        return Ok(new { toplam, sayfa, boyut, veri });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Getir(int id)
    {
        var demirbas = await _db.Demirbaslar
            .Where(d => d.Id == id)
            .Select(d => new { d.Id, d.Ad, d.SeriNo, d.Kategori, d.Durum, d.BirimId, BirimAd = d.Birim!.Ad })
            .FirstOrDefaultAsync();

        if (demirbas == null) return NotFound(new { mesaj = "Demirbaş bulunamadı." });

        var gecmis = await _db.ZimmetKayitlari
            .Where(z => z.DemirbasId == id)
            .OrderByDescending(z => z.VerilisTarihi)
            .Select(z => new { z.Id, PersonelAd = z.Personel!.AdSoyad, z.VerilisTarihi, z.IadeTarihi, z.Aciklama })
            .ToListAsync();

        return Ok(new { demirbas, zimmetGecmisi = gecmis });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Ekle(DemirbasDto dto)
    {
        if (!await _db.Birimler.AnyAsync(b => b.Id == dto.BirimId))
            return BadRequest(new { mesaj = "Geçersiz birim." });

        if (await _db.Demirbaslar.AnyAsync(d => d.SeriNo == dto.SeriNo))
            return BadRequest(new { mesaj = "Bu seri numarası zaten kayıtlı." });

        var d = new Demirbas
        {
            Ad = dto.Ad,
            SeriNo = dto.SeriNo,
            Kategori = dto.Kategori,
            Durum = dto.Durum,
            BirimId = dto.BirimId
        };
        _db.Demirbaslar.Add(d);
        await _db.SaveChangesAsync();

        await BildirimGonderAsync("Yeni Demirbaş Eklendi", $"{d.Ad} ({d.SeriNo}) eklendi.", "success");

        return CreatedAtAction(nameof(Getir), new { id = d.Id },
            new { d.Id, d.Ad, d.SeriNo, d.Kategori, d.Durum, d.BirimId });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Guncelle(int id, DemirbasDto dto)
    {
        var d = await _db.Demirbaslar.FindAsync(id);
        if (d == null) return NotFound(new { mesaj = "Demirbaş bulunamadı." });

        if (!await _db.Birimler.AnyAsync(b => b.Id == dto.BirimId))
            return BadRequest(new { mesaj = "Geçersiz birim." });

        if (await _db.Demirbaslar.AnyAsync(x => x.SeriNo == dto.SeriNo && x.Id != id))
            return BadRequest(new { mesaj = "Bu seri numarası başka bir demirbaşta kayıtlı." });

        d.Ad = dto.Ad;
        d.SeriNo = dto.SeriNo;
        d.Kategori = dto.Kategori;
        d.BirimId = dto.BirimId;
        if (d.Durum != "Zimmetli") d.Durum = dto.Durum;   // zimmetli demirbaşın durumu iade ile değişir

        await _db.SaveChangesAsync();

        await BildirimGonderAsync("Demirbaş Güncellendi", $"{d.Ad} ({d.SeriNo}) güncellendi.", "info");

        return Ok(new { d.Id, d.Ad, d.SeriNo, d.Kategori, d.Durum, d.BirimId });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Sil(int id)
    {
        var d = await _db.Demirbaslar.FindAsync(id);
        if (d == null) return NotFound(new { mesaj = "Demirbaş bulunamadı." });

        if (await _db.ZimmetKayitlari.AnyAsync(z => z.DemirbasId == id))
            return BadRequest(new { mesaj = "Zimmet geçmişi olan demirbaş silinemez." });

        _db.Demirbaslar.Remove(d);
        await _db.SaveChangesAsync();

        await BildirimGonderAsync("Demirbaş Silindi", $"{d.Ad} ({d.SeriNo}) silindi.", "warning");

        return NoContent();
    }
}