using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TheNewsToday.Data;
using TheNewsToday.Models;
using TheNewsToday.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Конфигурация на Базата Данни
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Конфигурация на Identity
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequiredLength = 6;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Регистрация на услуги
builder.Services.AddScoped<NewsService, NewsService>();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// --- КОНФИГУРАЦИЯ НА СЕСИИТЕ ---
builder.Services.AddDistributedMemoryCache(); // Нужно за сесиите
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Сесията изтича след 30 мин активност
    options.Cookie.HttpOnly = true; // Защита срещу XSS
    options.Cookie.IsEssential = true; // Важно за GDPR
});

var app = builder.Build();

// --- ВАЖНО: МЕСТОПОЛОЖЕНИЕТО НА SEEDING ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await SeedRolesAndAdminAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Грешка при seeding.");
    }
}

// 4. Middleware Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting(); // Първо рутиране

// --- АКТИВИРАНЕ НА СЕСИИТЕ (Точно тук!) ---
app.UseSession();

app.UseAuthentication(); // След сесиите
app.UseAuthorization();

// 1. Маршрут за Areas (Админ панела)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// 2. Стандартен маршрут (За News, Home и т.н.)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();

// --- ДЕФИНИЦИЯ НА МЕТОДА ЗА SEEDING ---
async Task SeedRolesAndAdminAsync(IServiceProvider services)
{
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Admin", "Moderator", "User", "Guest" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    var adminEmail = "admin@thenewstoday.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            DisplayName = "System Admin",
            Bio = "Главна система за сигурност.",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(adminUser, "Admin123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}