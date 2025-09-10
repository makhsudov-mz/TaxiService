using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Responses;
public class DriverOptimizationResponseDto
{
    public Guid DriverId { get; set; }
    public double ETA { get; set; }
}
