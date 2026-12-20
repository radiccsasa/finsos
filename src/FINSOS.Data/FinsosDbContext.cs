using FINSOS.Entities;
using Microsoft.EntityFrameworkCore;

namespace FINSOS.Data;

public class FinsosDbContext : DbContext
{
    public FinsosDbContext(DbContextOptions<FinsosDbContext> options) : base(options) { }

    public DbSet<Korisnik> Korisnici => Set<Korisnik>();
    public DbSet<Kategorija> Kategorije => Set<Kategorija>();
    public DbSet<Lokacija> Lokacije => Set<Lokacija>();
    public DbSet<StatusPrijave> Statusi => Set<StatusPrijave>();
    public DbSet<Prijava> Prijave => Set<Prijava>();
    public DbSet<IstorijaStatusa> IstorijaStatusa => Set<IstorijaStatusa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Prijava>()
            .HasOne(p => p.Korisnik)
            .WithMany(k => k.PrijavljenePrijave)
            .HasForeignKey(p => p.KorisnikId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Prijava>()
            .HasOne(p => p.Kategorija)
            .WithMany(k => k.Prijave)
            .HasForeignKey(p => p.KategorijaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Prijava>()
            .HasOne(p => p.Lokacija)
            .WithMany(l => l.Prijave)
            .HasForeignKey(p => p.LokacijaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Prijava>()
            .HasOne(p => p.Status)
            .WithMany(s => s.Prijave)
            .HasForeignKey(p => p.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<IstorijaStatusa>()
            .HasOne(i => i.Prijava)
            .WithMany(p => p.Istorija)
            .HasForeignKey(i => i.PrijavaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IstorijaStatusa>()
            .HasOne(i => i.Status)
            .WithMany(s => s.Istorija)
            .HasForeignKey(i => i.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        // many-to-many: Prijava <-> Korisnik (tehnicari dodeljeni prijavi), preko spojne tabele PrijavaTehnicar
        modelBuilder.Entity<Prijava>()
            .HasMany(p => p.Tehnicari)
            .WithMany(k => k.DodeljenePrijave)
            .UsingEntity(join => join.ToTable("PrijavaTehnicar"));

        modelBuilder.Entity<Korisnik>()
            .HasIndex(k => k.Email)
            .IsUnique();
    }
}
