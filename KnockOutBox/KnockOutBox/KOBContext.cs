using System.Reflection;
using KnockOutBox.Entity;
using Microsoft.EntityFrameworkCore;

namespace KnockOutBox;

public class KOBContext : DbContext
{
    public KOBContext(DbContextOptions<KOBContext> options)
        : base(options)
    {
    }

    public DbSet<Events> Events { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}

