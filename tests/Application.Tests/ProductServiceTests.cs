using Application.DTOs;
using Application.Services;
using FluentAssertions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task CreateProductAsync_ShouldPersistProduct()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new ApplicationDbContext(options);
        var service = new ProductService(context);

        var created = await service.CreateProductAsync(new CreateProductRequest { ProductName = "Laptop", CreatedBy = "tester" }, CancellationToken.None);

        created.ProductName.Should().Be("Laptop");
        context.Products.Should().ContainSingle(p => p.ProductName == "Laptop");
    }
}
