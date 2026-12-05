using BookShop.Cart.Application.Abstractions.Data;
using BookShop.Shared;
using BookShop.Shared.Aspire;
using BuildingBlocks.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace BookShop.Cart.Infrastructure.Persistence;

public sealed class CartDbContext(
    DbContextOptions<CartDbContext> options
) : DbContext(options), IUnitOfWork, ICartDbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(ServiceNames.Cart);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CartDbContext).Assembly);

        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
    }
}
