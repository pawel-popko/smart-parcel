using Microsoft.EntityFrameworkCore;

namespace SmartParcelApi.Data;

public sealed class ParcelDbContext : DbContext
{
    public ParcelDbContext(DbContextOptions<ParcelDbContext> options)
        : base(options)
    {
    }
}
