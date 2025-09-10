using Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;
public class ApplicationDbContext : DbContext
{
    public DbSet<Route> Routes { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<GeoZone> GeoZones { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Route>().OwnsOne(r => r.Distance);
        modelBuilder.Entity<Route>().OwnsOne(r => r.Duration);
        modelBuilder.Entity<Route>().OwnsOne(r => r.StartPoint);
        modelBuilder.Entity<Route>().OwnsOne(r => r.EndPoint);
        modelBuilder.Entity<Driver>().OwnsOne(d => d.Location);
        modelBuilder.Entity<GeoZone>().OwnsMany(g => g.Polygon);
    }
}