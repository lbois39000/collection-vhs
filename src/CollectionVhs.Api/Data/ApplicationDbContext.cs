using CollectionVhs.Api.Identity;
using CollectionVhs.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CollectionVhs.Api.Data;

public sealed class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Film> Films => Set<Film>();

    public DbSet<FilmCategory> Categories => Set<FilmCategory>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users");
            entity.Property(user => user.Name)
                .HasMaxLength(120)
                .IsRequired();
        });

        builder.Entity<FilmCategory>(entity =>
        {
            entity.ToTable("Categories");
            entity.Property(category => category.Name)
                .HasMaxLength(100)
                .IsRequired();
            entity.HasIndex(category => category.Name)
                .IsUnique();
        });

        builder.Entity<Film>(entity =>
        {
            entity.ToTable("Films");
            entity.Property(film => film.Title)
                .HasMaxLength(255)
                .IsRequired();
            entity.Property(film => film.Price)
                .HasPrecision(10, 2);
            entity.Property(film => film.ReleaseYear);
            entity.Property(film => film.Director)
                .HasMaxLength(255);
            entity.Property(film => film.CastMembers)
                .HasMaxLength(500);
            entity.Property(film => film.ImageBlobName)
                .HasMaxLength(512);
            entity.HasOne(film => film.Category)
                .WithMany(category => category.Films)
                .HasForeignKey(film => film.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
