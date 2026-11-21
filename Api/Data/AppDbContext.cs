using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Birim> Birimler => Set<Birim>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Demirbas> Demirbaslar => Set<Demirbas>();
    public DbSet<ZimmetKaydi> ZimmetKayitlari => Set<ZimmetKaydi>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Demirbas>().HasIndex(d => d.SeriNo).IsUnique();   // seri no tekrar edemez
        b.Entity<User>().HasIndex(u => u.Email).IsUnique();  
         b.Entity<Personel>()
        .HasOne(p => p.Birim).WithMany(x => x.Personeller)
        .HasForeignKey(p => p.BirimId)
        .OnDelete(DeleteBehavior.Restrict);

    b.Entity<Demirbas>()
        .HasOne(d => d.Birim).WithMany(x => x.Demirbaslar)
        .HasForeignKey(d => d.BirimId)
        .OnDelete(DeleteBehavior.Restrict);

    b.Entity<ZimmetKaydi>()
        .HasOne(z => z.Demirbas).WithMany()
        .HasForeignKey(z => z.DemirbasId)
        .OnDelete(DeleteBehavior.Restrict);

    b.Entity<ZimmetKaydi>()
        .HasOne(z => z.Personel).WithMany()
        .HasForeignKey(z => z.PersonelId)
        .OnDelete(DeleteBehavior.Restrict);      // e-posta tekrar edemez
    }
}
