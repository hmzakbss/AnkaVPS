using AnkaVPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnkaVPS.Infrastructure.Data.Configurations;

/// <summary>
/// Employee entity'sinin veritabanı tablo, kolon ve index kurallarını tanımlar.
/// </summary>
public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.SicilNo)
            .IsRequired()
            .HasMaxLength(50);

        // Sicil numarası her personel için benzersiz olmalıdır.
        builder.HasIndex(e => e.SicilNo)
            .IsUnique();

        builder.Property(e => e.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.Department)
            .IsRequired();

        // Tarih bilgisini saat bileşeni olmadan DateOnly olarak saklar.
        builder.Property(e => e.HireDate)
            .HasColumnType("TEXT")
            .IsRequired();
    }
}
