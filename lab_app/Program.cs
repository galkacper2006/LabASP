
using lab_app.Middleware;
using lab_app.Filters;
using lab_app.Data;
using Microsoft.EntityFrameworkCore;
using lab_app.Services;
using lab_app.Gravity.Data;

namespace lab_app;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllersWithViews(options =>
        {
            options.Filters.Add<GlobalExceptionFilter>();
        });

        builder.Services.AddScoped<GlobalExceptionFilter>();
        builder.Services.AddScoped<LogActionFilter>();
        builder.Services.AddScoped<MeasureTimeFilter>();
        builder.Services.AddSingleton<RequestStats>();

        // LAB 4 - Entity Framework Core + SQLite
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(
                builder.Configuration.GetConnectionString("Default")));

        builder.Services.AddScoped<IBookService, BookService>();
        builder.Services.AddScoped<PublisherReportRepository>();

        // LAB 5 - Database First + SQLite (gravity.db)
        
        builder.Services.AddDbContext<GravityContext>(options =>
        {
            options.UseSqlite(
                builder.Configuration.GetConnectionString("Gravity"));

            options.UseLazyLoadingProxies();

            options.LogTo(Console.WriteLine, LogLevel.Information);
        });

                

        var app = builder.Build();

        // Migracje tylko dla bazy z Lab 4
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            await db.Database.MigrateAsync();
        }

        app.UseMiddleware<RequestTimingMiddleware>();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseStatusCodePagesWithReExecute(
            "/Home/HttpStatus",
            "?code={0}");

        app.UseRouting();
        app.UseAuthorization();

        app.MapStaticAssets();

        // Trasy z Lab 3
        app.MapControllerRoute(
            "books-by-year",
            "books/year/{year:int:min(1450)}",
            new { controller = "Book", action = "ByYear" });

        app.MapControllerRoute(
            "books-by-isbn",
            "books/isbn/{isbn:regex(^\\d{{13}}$)}",
            new { controller = "Book", action = "ByIsbn" });

        app.MapControllerRoute(
            "archive",
            "archive/{year:int}/{month:int:range(1,12)}",
            new { controller = "Book", action = "Archive" });

        app.MapControllerRoute(
            "docs",
            "docs/{*path}",
            new { controller = "Home", action = "Docs" });

        // LAB 5 - Obszar Gravity
        app.MapAreaControllerRoute(
            name: "gravity-area",
            areaName: "Gravity",
            pattern: "Gravity/{controller=Books}/{action=Index}/{id?}");

        // LAB 3 - Obszar Admin
        app.MapControllerRoute(
            "admin-area",
            "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

        // Trasa domyślna
        app.MapControllerRoute(
            "default",
            "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}
