using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using MVCProjesi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity ayarları
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<UygulamaDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
});

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UygulamaDbContext>();

    if (!context.AracTurleri.Any())
    {
        context.AracTurleri.AddRange(
            new AracTuru { AracTuruAdi = "SUV" },
            new AracTuru { AracTuruAdi = "Sedan" },
            new AracTuru { AracTuruAdi = "Hatchback" }
        );

        context.SaveChanges();
    }

    // Araç durumlarını oluştur
    if (!context.StatusLookups.Any())
    {
        context.StatusLookups.AddRange(
            new StatusLookup { DurumAdi = "Beklemede" },
            new StatusLookup { DurumAdi = "İnceleniyor" },
            new StatusLookup { DurumAdi = "Onaylandı" },
            new StatusLookup { DurumAdi = "Reddedildi" }
        );

        context.SaveChanges();
    }

    // Rolleri oluştur
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    if (!roleManager.RoleExistsAsync("Admin").Result)
    {
        roleManager.CreateAsync(new IdentityRole("Admin")).Wait();
    }

    if (!roleManager.RoleExistsAsync("User").Result)
    {
        roleManager.CreateAsync(new IdentityRole("User")).Wait();
    }

    // Mevcut kullanıcıya Admin rolü ver
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    var adminKullanici = userManager.FindByEmailAsync("ebrarsnmz1701@gmail.com").Result;

    if (adminKullanici != null)
    {
        if (!userManager.IsInRoleAsync(adminKullanici, "Admin").Result)
        {
            userManager.AddToRoleAsync(adminKullanici, "Admin").Wait();
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();