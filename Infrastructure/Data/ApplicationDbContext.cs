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

        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Route>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.OwnsOne(r => r.StartPoint, sp =>
            {
                sp.Property(s => s.Latitude).HasColumnName("StartLatitude");
                sp.Property(s => s.Longitude).HasColumnName("StartLongitude");
            });

            entity.OwnsOne(r => r.EndPoint, ep =>
            {
                ep.Property(e => e.Latitude).HasColumnName("EndLatitude");
                ep.Property(e => e.Longitude).HasColumnName("EndLongitude");
            });

            entity.OwnsMany(r => r.Waypoints, w =>
            {
                w.WithOwner().HasForeignKey("RouteId");
                w.Property<int>("Id");
                w.HasKey("Id");
                w.Property(wp => wp.Latitude).HasColumnName("WaypointLatitude");
                w.Property(wp => wp.Longitude).HasColumnName("WaypointLongitude");
                w.ToTable("RouteWaypoints");
            });

            entity.OwnsOne(r => r.Distance, d =>
            {
                d.Property(dist => dist.ValueInMetr).HasColumnName("DistanceValue");
            });

            entity.OwnsOne(r => r.Duration, d =>
            {
                d.Property(dur => dur.ValueInSecond).HasColumnName("DurationValue");
            });
        });
    }
}