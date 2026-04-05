using Microsoft.EntityFrameworkCore;
using ObservatorioITM.Domain.Entities;

namespace ObservatorioITM.DataAccess.Context;

public class ObservatoryDbContext : DbContext
{
    public ObservatoryDbContext(DbContextOptions<ObservatoryDbContext> options)
        : base(options)
    {
    }

    //DbSets
    public DbSet<AstronomyEvent> AstronomyEvents => Set<AstronomyEvent>();
    public DbSet<User> Users => Set<User>();
    public DbSet<AtmosphericCondition> AtmosphericConditions => Set<AtmosphericCondition>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //Configuración de AstronomyEvent
        modelBuilder.Entity<AstronomyEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Location).IsRequired().HasMaxLength(200);
            entity.Property(e => e.EventDate).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired(false);
            entity.HasIndex(e => e.EventDate);
            entity.HasIndex(e => e.Status);
        });

        //Configuración de User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(200);
            entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
            entity.Property(u => u.Role).IsRequired();
            entity.Property(u => u.CreatedAt).IsRequired();
            entity.Property(u => u.UpdatedAt).IsRequired(false);
            entity.HasIndex(u => u.Email).IsUnique();
        });

        //Configuración de AtmosphericCondition
        modelBuilder.Entity<AtmosphericCondition>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.CloudCover).IsRequired();
            entity.Property(c => c.Humidity).IsRequired();
            entity.Property(c => c.Temperature).IsRequired();
            entity.Property(c => c.WindSpeed).IsRequired();
            entity.Property(c => c.SkyCondition).IsRequired().HasMaxLength(50);
            entity.Property(c => c.Timestamp).IsRequired();
            entity.Property(c => c.CreatedAt).IsRequired();
            entity.Property(c => c.UpdatedAt).IsRequired(false);
            entity.HasIndex(c => c.Timestamp);
        });
    }
}