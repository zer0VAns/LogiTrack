using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using LogiTrack.Data;
using LogiTrack.Models;

var builder = WebApplication.CreateBuilder(args);

// Register LogiTrackContext for dependency injection
builder.Services.AddDbContext<LogiTrackContext>(options =>
    options.UseSqlite("Data Source=logitrack.db"));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<LogiTrackContext>()
    .AddDefaultTokenProviders();

builder.Services.AddMemoryCache();
builder.Services.AddControllers();

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["Secret"] ?? "ChangeThisSecretToAStrongValue";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "LogiTrack",
        ValidAudience = jwtSettings["Audience"] ?? "LogiTrackUsers",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        RoleClaimType = ClaimTypes.Role
    };
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LogiTrackContext>();
    context.Database.EnsureCreated();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    Console.WriteLine("=== LogiTrack Test Output ===");
    Console.WriteLine("Starting database seeding and inventory inspection...");

    if (!context.InventoryItems.Any())
    {
        context.InventoryItems.AddRange(new List<InventoryItem>
        {
            new InventoryItem { Name = "Pallet Jack", Quantity = 12, Location = "Warehouse A" },
            new InventoryItem { Name = "Forklift",    Quantity = 3,  Location = "Warehouse B" },
            new InventoryItem { Name = "Hand Truck",  Quantity = 25, Location = "Warehouse A" },
        });
        context.SaveChanges();
        Console.WriteLine("Added 3 test inventory items.");
    }
    else
    {
        Console.WriteLine("Test inventory already exists.");
    }

    var managerRole = "Manager";
    if (!await roleManager.RoleExistsAsync(managerRole))
    {
        await roleManager.CreateAsync(new IdentityRole(managerRole));
        Console.WriteLine("Created Manager role.");
    }

    var managerEmail = "manager@logitrack.local";
    var managerUser = await userManager.FindByEmailAsync(managerEmail);
    if (managerUser == null)
    {
        managerUser = new ApplicationUser
        {
            UserName = managerEmail,
            Email = managerEmail
        };

        var managerPassword = secretKey ?? "P@ssw0rd1!";
        var createResult = await userManager.CreateAsync(managerUser, managerPassword);
        if (createResult.Succeeded)
        {
            await userManager.AddToRoleAsync(managerUser, managerRole);
            Console.WriteLine($"Created and assigned Manager role to {managerEmail} using JwtSettings secret as password.");
        }
        else
        {
            Console.WriteLine("Failed to create default manager user using JwtSettings secret as password. Errors:");
            foreach (var error in createResult.Errors)
                Console.WriteLine(error.Description);

            Console.WriteLine("Attempting fallback creation with the original default password...");
            var fallbackResult = await userManager.CreateAsync(managerUser, "P@ssw0rd1!");
            if (fallbackResult.Succeeded)
            {
                await userManager.AddToRoleAsync(managerUser, managerRole);
                Console.WriteLine($"Created and assigned Manager role to {managerEmail} using fallback password.");
            }
            else
            {
                Console.WriteLine("Fallback creation also failed:");
                foreach (var error in fallbackResult.Errors)
                    Console.WriteLine(error.Description);
            }
        }
    }
    else if (!await userManager.IsInRoleAsync(managerUser, managerRole))
    {
        await userManager.AddToRoleAsync(managerUser, managerRole);
        Console.WriteLine($"Assigned Manager role to existing user {managerEmail}.");
    }

    var items = context.InventoryItems.ToList();
    Console.WriteLine($"Inventory count: {items.Count}");
    foreach (var item in items)
    {
        Console.WriteLine($"ItemId: {item.ItemId} | Name: {item.Name} | Quantity: {item.Quantity} | Location: {item.Location}");
    }

    Console.WriteLine("=== LogiTrack Test Output Complete ===");
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();