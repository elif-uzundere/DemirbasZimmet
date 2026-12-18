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
public class BirimlerController : ControllerBase
{
    private readonly AppDbContext _db;

    public BirimlerController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var birimler = await _db.Birimler
            .OrderBy(b => b.Ad)
            .ToListAsync();
        return Ok(birimler);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var birim = await _db.Birimler.FindAsync(id);
        if (birim == null) return NotFound("Birim bulunamadı.");
        return Ok(birim);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(BirimDto dto)
    {
        var birim = new Birim
        {
            Ad = dto.Ad
        };

        _db.Birimler.Add(birim);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = birim.Id }, birim);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, BirimDto dto)
    {
        var birim = await _db.Birimler.FindAsync(id);
        if (birim == null) return NotFound("Birim bulunamadı.");

        birim.Ad = dto.Ad;
        await _db.SaveChangesAsync();

        return Ok(birim);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var birim = await _db.Birimler.FindAsync(id);
        if (birim == null) return NotFound("Birim bulunamadı.");

        _db.Birimler.Remove(birim);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}