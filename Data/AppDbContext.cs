using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Chamado> Chamado { get; set; }
}

// Minimal Chamado entity to resolve missing type error.
public class Chamado
{
    public int Id { get; set; }
    // Add other properties as needed
}