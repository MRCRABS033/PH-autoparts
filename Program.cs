using BlazorSample.Components;
using BlazorSample.Data;
using BlazorSample.Models;
using BlazorSample.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Inventory")));
builder.Services.AddScoped<AdminSession>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    db.Database.EnsureCreated();

    if (!db.Parts.Any())
    {
        db.Parts.AddRange(
            new Part
            {
                Code = "BAL-001",
                Name = "Balatas delanteras",
                Brand = "Bosch",
                Model = "Civic",
                Year = 2018,
                Cost = 25.00m,
                Price = 45.00m,
                Quantity = 12,
                Available = true
            },
            new Part
            {
                Code = "FIL-010",
                Name = "Filtro de aceite",
                Brand = "Mann",
                Model = "Corolla",
                Year = 2020,
                Cost = 6.50m,
                Price = 12.00m,
                Quantity = 30,
                Available = true
            }
        );
        db.SaveChanges();
    }
}

app.Run();
