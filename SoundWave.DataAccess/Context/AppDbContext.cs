using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SoundWave.Entity.Entities;

namespace SoundWave.DataAccess.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, AppRole, int>(options)
{
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identity tablolarının ayarları base çağrısından gelir, silinmemeli.
        base.OnModelCreating(builder);

        builder.Entity<Artist>().Property(x => x.Name).HasMaxLength(150);
        builder.Entity<Album>().Property(x => x.Title).HasMaxLength(200);
        builder.Entity<Song>().Property(x => x.Title).HasMaxLength(200);
    }
}
