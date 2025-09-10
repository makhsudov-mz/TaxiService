using Domain.ValueObjects;

namespace Domain.Entities;
public class Route
{
    public Guid Id { get; set; }
    public Coordinate StartPoint { get; set; }
    public Coordinate EndPoint { get; set; }
    public List<Coordinate> Waypoints { get; set; } = new List<Coordinate>(); 
    public Distance Distance { get; set; }
    public Duration Duration { get; set; }
}