using AnkaVPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AnkaVPS.Infrastructure.Data;

/// <summary>
/// Uygulamanın SQLite veritabanı bağlamını ve Fluent API konfigürasyonlarını yönetir.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<ProductionRecord> ProductionRecords => Set<ProductionRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        // SQLite yerel olarak decimal veri tipini desteklemez (metin veya kayan nokta olarak saklar)
        // ve bu durum ORDER BY / karşılaştırma sorgularında hataya yol açabilir.
        // Bu nedenle tüm decimal alanlar için double'a dönüştüren Value Converter tanımlanmıştır.
        configurationBuilder.Properties<decimal>()
            .HaveConversion<DecimalToDoubleConverter>();
    }

    private sealed class DecimalToDoubleConverter : ValueConverter<decimal, double>
    {
        public DecimalToDoubleConverter()
            : base(v => (double)v, v => (decimal)v)
        {
        }
    }
}
