using Api.Data;
using Api.Dtos;
using Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/zimmetler")]
[Authorize]
public class ZimmetlerController : ControllerBase
{
    private readonly AppDbContext _db;

    public ZimmetlerController(AppDbContext db)
    {
        _db = db;
    }

    // /api/zimmetler?aktif=true  -> sadece iade edilmemiş zimmetler
    [HttpGet]
    public async Task<IActionResult> Listele(bool? aktif)
    {
        var sorgu = _db.ZimmetKayitlari.AsQueryable();
        if (aktif == true) sorgu = sorgu.Where(z => z.IadeTarihi == null);

        var liste = await sorgu
            .OrderByDescending(z => z.VerilisTarihi)
            .Select(z => new
            {
                z.Id,
                z.DemirbasId,
                DemirbasAd = z.Demirbas!.Ad,
                z.PersonelId,
                PersonelAd = z.Personel!.AdSoyad,
                z.VerilisTarihi,
                z.IadeTarihi,
                z.Aciklama
            })
            .ToListAsync();

        return Ok(liste);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Zimmetle(ZimmetDto dto)
    {
        var demirbas = await _db.Demirbaslar.FindAsync(dto.DemirbasId);
        if (demirbas == null) return NotFound(new { mesaj = "Demirbaş bulunamadı." });

        var personel = await _db.Personeller.FindAsync(dto.PersonelId);
        if (personel == null) return NotFound(new { mesaj = "Personel bulunamadı." });

        if (demirbas.Durum != "Depoda")
            return BadRequest(new { mesaj = $"Bu demirbaş zimmetlenemez (durumu: {demirbas.Durum})." });

        var kayit = new ZimmetKaydi
        {
            DemirbasId = dto.DemirbasId,
            PersonelId = dto.PersonelId,
            Aciklama = dto.Aciklama
        };
        demirbas.Durum = "Zimmetli";

        _db.ZimmetKayitlari.Add(kayit);
        await _db.SaveChangesAsync();

        return StatusCode(201, new
        {
            kayit.Id,
            DemirbasAd = demirbas.Ad,
            PersonelAd = personel.AdSoyad,
            kayit.VerilisTarihi
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/iade")]
    public async Task<IActionResult> Iade(int id)
    {
        var kayit = await _db.ZimmetKayitlari
            .Include(z => z.Demirbas)
            .FirstOrDefaultAsync(z => z.Id == id);

        if (kayit == null) return NotFound(new { mesaj = "Zimmet kaydı bulunamadı." });
        if (kayit.IadeTarihi != null) return BadRequest(new { mesaj = "Bu zimmet zaten iade edilmiş." });

        kayit.IadeTarihi = DateTime.UtcNow;
        kayit.Demirbas!.Durum = "Depoda";
        await _db.SaveChangesAsync();

        return Ok(new { kayit.Id, kayit.IadeTarihi });
    }
}