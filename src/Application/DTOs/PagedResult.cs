namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Bir veritabanı sorgusundan istenen sayfayı ve toplam kayıt sayısını taşır.
/// </summary>
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
