using App_Voyage.Areas.Identity.Data;
using App_Voyage.Data;
using App_Voyage.Models;
using App_Voyage.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<BdAeroportContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("gestionAeroportContextConnection")));

builder.Services.AddDbContext<App_VoyageContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("gestionAeroportContextConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<App_VoyageContext>()
    .AddDefaultUI()
    .AddDefaultTokenProviders();

builder.Services.AddTransient<IEmailSender, EmailSender>();

builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
    options.TokenLifespan = TimeSpan.FromHours(2));

builder.Services.AddRazorPages();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Admin", "User", "Gerant", "Vendeur" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    async Task EnsureUserWithRoleAsync(string email, string nom, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Nom = nom,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                return;
            }
        }
        else if (!user.EmailConfirmed)
        {
            user.EmailConfirmed = true;
            await userManager.UpdateAsync(user);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }

    // Compte Admin et User pour tester les rôles
    await EnsureUserWithRoleAsync("admin@emsi.ma", "Admin", "Admin@123", "Admin");
    await EnsureUserWithRoleAsync("user@emsi.ma", "User", "User@123", "User");

    // Compte Gerant principal (Partie 11.1)
    await EnsureUserWithRoleAsync("nouhaila.bensalah@emsi.ma", "Nouha", "Gerant@123", "Gerant");

    // Liste de 4 comptes Gerant (Partie 11.2)
    var gerants = new (string Email, string Nom)[]
    {
        ("gerant1@emsi.ma", "Gerant Un"),
        ("gerant2@emsi.ma", "Gerant Deux"),
        ("gerant3@emsi.ma", "Gerant Trois"),
        ("gerant4@emsi.ma", "Gerant Quatre")
    };
    foreach (var (email, nom) in gerants)
    {
        await EnsureUserWithRoleAsync(email, nom, "Gerant@123", "Gerant");
    }

    // Liste de 4 comptes Vendeur (Partie 11.3)
    var vendeurs = new (string Email, string Nom)[]
    {
        ("vendeur1@emsi.ma", "Vendeur Un"),
        ("vendeur2@emsi.ma", "Vendeur Deux"),
        ("vendeur3@emsi.ma", "Vendeur Trois"),
        ("vendeur4@emsi.ma", "Vendeur Quatre")
    };
    foreach (var (email, nom) in vendeurs)
    {
        await EnsureUserWithRoleAsync(email, nom, "Vendeur@123", "Vendeur");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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

app.MapRazorPages();

app.Run();
