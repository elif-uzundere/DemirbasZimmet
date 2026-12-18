using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Api.Tests;

public class DemirbasTests
{
    private AppDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task Birim_Eklenebilmeli()
    {
        using var db = GetInMemoryDb();
        var birim = new Birim { Ad = "Bilgi İşlem" };
        db.Birimler.Add(birim);
        await db.SaveChangesAsync();

        var kayit = await db.Birimler.FirstOrDefaultAsync();
        Assert.NotNull(kayit);
        Assert.Equal("Bilgi İşlem", kayit.Ad);
    }

    [Fact]
    public async Task Personel_Birime_Bagli_Eklenebilmeli()
    {
        using var db = GetInMemoryDb();
        var birim = new Birim { Ad = "İnsan Kaynakları" };
        db.Birimler.Add(birim);
        await db.SaveChangesAsync();

        var personel = new Personel { AdSoyad = "Ahmet Yılmaz", Telefon = "05551112233", BirimId = birim.Id };
        db.Personeller.Add(personel);
        await db.SaveChangesAsync();

        var kayit = await db.Personeller.Include(p => p.Birim).FirstOrDefaultAsync();
        Assert.NotNull(kayit);
        Assert.Equal("İnsan Kaynakları", kayit.Birim!.Ad);
    }

    [Fact]
    public async Task Demirbas_Eklenebilmeli()
    {
        using var db = GetInMemoryDb();
        var demirbas = new Demirbas { Ad = "Dell Laptop" };
        db.Demirbaslar.Add(demirbas);
        await db.SaveChangesAsync();

        var kayit = await db.Demirbaslar.FirstOrDefaultAsync();
        Assert.NotNull(kayit);
        Assert.Equal("Dell Laptop", kayit.Ad);
    }

    [Fact]
    public async Task Demirbas_Guncellenebilmeli()
    {
        using var db = GetInMemoryDb();
        var demirbas = new Demirbas { Ad = "Monitör 24" };
        db.Demirbaslar.Add(demirbas);
        await db.SaveChangesAsync();

        demirbas.Ad = "Monitör 27";
        await db.SaveChangesAsync();

        var kayit = await db.Demirbaslar.FirstOrDefaultAsync();
        Assert.Equal("Monitör 27", kayit!.Ad);
    }

    [Fact]
    public async Task Demirbas_Silinebilmeli()
    {
        using var db = GetInMemoryDb();
        var demirbas = new Demirbas { Ad = "Klavye" };
        db.Demirbaslar.Add(demirbas);
        await db.SaveChangesAsync();

        db.Demirbaslar.Remove(demirbas);
        await db.SaveChangesAsync();

        Assert.Empty(db.Demirbaslar);
    }
}