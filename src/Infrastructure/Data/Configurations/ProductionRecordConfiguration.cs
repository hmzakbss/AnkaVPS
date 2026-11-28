using AnkaVPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnkaVPS.Infrastructure.Data.Configurations;

/// <summary>
/// ProductionRecord entity'sinin veritabanı tablo, ilişki ve bileşik tekil index kurallarını tanımlar.
/// </summary>
public class ProductionRecordConfiguration : IEntityTypeConfiguration<ProductionRecord>
{
    public void Configure(EntityTypeBuilder<ProductionRecord> builder)
    {
        builder.ToTable("ProductionRecords");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Date)
            .HasColumnType("TEXT")
            .IsRequired();

        builder.Property(p => p.Shift)
            .IsRequired();

        builder.Property(p => p.ProducedQuantity)
            .IsRequired();

        builder.Property(p => p.DefectiveQuantity)
            .IsRequired();

        builder.HasOne(p => p.Employee)
            .WithMany(e => e.ProductionRecords)
            .HasForeignKey(p => p.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Aynı personel, aynı gün ve aynı vardiya için ikinci bir kayıt girilemez.
        builder.HasIndex(p => new { p.EmployeeId, p.Date, p.Shift })
            .IsUnique();
    }
}
