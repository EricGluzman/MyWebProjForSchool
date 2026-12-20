using CarZone.Data;
using CarZone.Services;
using CarZone.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services (dependency injection) ----------
builder.Services.AddControllersWithViews();

// The database: SQL Server, connection string from appsettings.json.
builder.Services.AddDbContext<CarZoneDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CarZoneDb")));

// Our services: controllers ask for the interface, and get this class.
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Log in with a cookie. The role (Customer / Admin) is saved inside the cookie.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// ---------- Create the database and fill it with demo data ----------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CarZoneDbContext>();
    await db.Database.MigrateAsync();   // creates the database and tables if they don't exist
    await DbSeeder.SeedAsync(db);
}

// ---------- The request pipeline ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();   // who are you? (reads the cookie)
app.UseAuthorization();    // are you allowed?

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
