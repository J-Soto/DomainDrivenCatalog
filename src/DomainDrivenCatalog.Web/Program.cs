using DomainDrivenCatalog.Application;
using DomainDrivenCatalog.Infrastructure;
using DomainDrivenCatalog.Infrastructure.Persistence;
using DomainDrivenCatalog.Infrastructure.Seeding;
using DomainDrivenCatalog.Web.Components;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Clean Architecture layer registration
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Register Blazor form validators from this assembly
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Database migration + seeding on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    await db.Database.MigrateAsync();
    await CatalogSeeder.SeedAsync(db, logger);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
