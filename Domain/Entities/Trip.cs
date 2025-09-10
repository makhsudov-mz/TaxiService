namespace Domain.Entities;
public class Trip
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid DriverId { get; set; }
    public Guid RouteId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}