using Microsoft.EntityFrameworkCore;

namespace DotnetShowcase.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<CityRequest> CityRequests => Set<CityRequest>();
}