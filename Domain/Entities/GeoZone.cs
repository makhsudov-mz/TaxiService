namespace Domain.Entities;
public class GeoZone
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public List<Coordinate> Polygon { get; set; } = new();
    public bool IsActive { get; set; }
}