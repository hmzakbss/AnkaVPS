using System.Globalization;
using AnkaVPS.Application.Interfaces;
using AnkaVPS.Application.Services;
using AnkaVPS.Infrastructure.Data;
using AnkaVPS.Infrastructure.Repositories;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// tr-TR kültür ayarları (virgüllü sayılar, gg.aa.yyyy tarih formatı, ₺ para birimi)
var defaultCulture = new CultureInfo("tr-TR");
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(defaultCulture),
    SupportedCultures = new[] { defaultCulture },
    SupportedUICultures = new[] { defaultCulture }
};

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Servis ve Repository DI kayıtları
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IProductionRecordRepository, ProductionRecordRepository>();
builder.Services.AddScoped<IProductionRecordService, ProductionRecordService>();
builder.Services.AddScoped<IBonusCalculator, BonusCalculator>();
builder.Services.AddScoped<IReportService, ReportService>();

var app = builder.Build();

// Uygulama başlarken migration uygula ve seed veriyi yükle
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Bekleyen migration varsa uygula; veritabanı yoksa oluşturur
    db.Database.Migrate();
    // Demo verisi yükle (zaten veri varsa atlanır)
    DbSeeder.Seed(db);
}

app.UseRequestLocalization(localizationOptions);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employee}/{action=Index}/{id?}");

app.Run();
