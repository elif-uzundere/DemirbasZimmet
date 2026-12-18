using Api.Data;
using Api.Dtos;
using Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PersonellerController : ControllerBase
{
    private readonly AppDbContext _db;

    public PersonellerController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var personeller = await _db.Personeller
            .Include(p => p.Birim)
            .OrderBy(p => p.AdSoyad)
            .ToListAsync();
        return Ok(personeller);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var personel = await _db.Personeller
            .Include(p => p.Birim)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (personel == null) return NotFound("Personel bulunamadı.");
        return Ok(personel);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(PersonelDto dto)
    {
        var birimVarMi = await _db.Birimler.AnyAsync(b => b.Id == dto.BirimId);
        if (!birimVarMi) return BadRequest("Geçersiz BirimId.");

        var personel = new Personel
        {
            AdSoyad = dto.AdSoyad,
            Telefon = dto.Telefon,
            BirimId = dto.BirimId
        };

        _db.Personeller.Add(personel);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = personel.Id }, personel);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, PersonelDto dto)
    {
        var personel = await _db.Personeller.FindAsync(id);
        if (personel == null) return NotFound("Personel bulunamadı.");

        personel.AdSoyad = dto.AdSoyad;
        personel.Telefon = dto.Telefon;
        personel.BirimId = dto.BirimId;
        await _db.SaveChangesAsync();

        return Ok(personel);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var personel = await _db.Personeller.FindAsync(id);
        if (personel == null) return NotFound("Personel bulunamadı.");

        _db.Personeller.Remove(personel);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}