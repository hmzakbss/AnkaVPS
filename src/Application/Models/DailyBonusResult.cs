using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnkaVPS.Application.Models;

/// <summary>
/// Günlük prim hesaplama servisinin ürettiği tek vardiya sonucunu temsil eder.
/// </summary>
public sealed class DailyBonusResult
{
    public int NetQuantity { get; init; }

    // Oran olarak saklanır (ör. 0.05m = %5). Üretim 0 ise oran tanımsız olduğundan null olur.
    public decimal? ErrorRate { get; init; }

    public int AppliedTarget { get; init; }

    // Neden metninde "(yeni personel %70)" bilgisini göstermek için kullanılır.
    public bool IsNewEmployeeTarget { get; init; }

    public decimal BonusAmount { get; init; }

    // Prim kazanılmadığında kullanıcıya gösterilecek Türkçe açıklama; prim varsa null.
    public string? NoBonusReason { get; init; }

    public bool IsBonusEarned => BonusAmount > 0m;
}