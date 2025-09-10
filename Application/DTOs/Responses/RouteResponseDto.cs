using Domain.Entities;

namespace Application.DTOs.Responses;
public class RouteResponseDto
{
    public List<Coordinate> Waypoints { get; set; }
    public double Distance { get; set; }
    public double Duration { get; set; }
}
