using Microsoft.EntityFrameworkCore;
using Site.Data.Entities;
namespace Site.Data;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<Image> Images => Set<Image>();
}