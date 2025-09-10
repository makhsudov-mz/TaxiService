using Domain.Entities;

namespace Application.DTOs.Requests;
public class RouteRequestDto
{
    public Coordinate StartPoint { get; set; }
    public Coordinate EndPoint { get; set; }
}
