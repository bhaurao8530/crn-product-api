using FluentAssertions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests;

public class ApplicationDbContextTests
{
    [Fact]
    public void CanCreateContextAndAddProduct()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);
        context.Products.Add(new Domain.Entities.Product { ProductName = "Monitor", CreatedBy = "tester", CreatedOn = DateTime.UtcNow });

        context.SaveChanges();

        context.Products.Should().ContainSingle();
    }
}
