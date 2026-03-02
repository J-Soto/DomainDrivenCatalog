using DomainDrivenCatalog.Domain.Products;
using DomainDrivenCatalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DomainDrivenCatalog.Infrastructure.Seeding;

/// <summary>
/// Seeds the catalog with 15 sample products using <see cref="Product.Create"/>
/// to respect all domain invariants.
/// </summary>
public static class CatalogSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger)
    {
        if (await context.Products.AnyAsync())
        {
            logger.LogInformation("Database already seeded — skipping.");
            return;
        }

        logger.LogInformation("Seeding catalog with sample products...");

        var products = new[]
        {
            Product.Create("Laptop Pro 16\"",        "LTPR0016", 1899.99m, 1100.00m, "USD", 25),
            Product.Create("Laptop Air 14\"",        "LTPA0014", 1299.99m,  800.00m, "USD", 40),
            Product.Create("Gaming Laptop X",        "GMLP00X1", 2499.99m, 1500.00m, "USD", 15),
            Product.Create("Ultrawide Monitor 34\"", "MN340ULT", 749.99m,  420.00m, "USD", 30),
            Product.Create("4K Monitor 27\"",        "MN274KHD", 549.99m,  310.00m, "USD", 50),
            Product.Create("Curved Monitor 32\"",    "MN32CURV", 629.99m,  350.00m, "USD", 35),
            Product.Create("Mechanical Keyboard",    "KBMECH01", 159.99m,   75.00m, "USD", 120),
            Product.Create("Wireless Keyboard",      "KBWRLS02", 89.99m,   40.00m, "USD", 200),
            Product.Create("Ergonomic Mouse",        "MSERG001", 79.99m,   35.00m, "USD", 180),
            Product.Create("Gaming Mouse RGB",       "MSGMRG02", 129.99m,   55.00m, "USD", 90),
            Product.Create("USB-C Docking Station",  "DKUSBC01", 249.99m,  130.00m, "USD", 60),
            Product.Create("Webcam 4K HDR",          "WC4KHDR1", 199.99m,   90.00m, "USD", 75),
            Product.Create("Noise-Cancel Headset",   "HSNC0001", 349.99m,  170.00m, "USD", 55),
            Product.Create("Portable SSD 2TB",       "SD2TBPT1", 179.99m,   95.00m, "USD", 100),
            Product.Create("Thunderbolt Cable 2m",   "CBTB2M01", 49.99m,   18.00m, "USD", 300),
        };

        foreach (var product in products)
            product.ClearDomainEvents();

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        logger.LogInformation("✅ Seeded {Count} products successfully.", products.Length);
    }
}
