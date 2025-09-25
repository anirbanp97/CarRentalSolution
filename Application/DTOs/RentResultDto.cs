using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class RentResultDto
    {
        public int TotalHours { get; set; }
        public int TotalKm { get; set; }
        public int BaseCost { get; set; }
        public int ExtraKmCost { get; set; }
        public int TotalCost { get; set; }
        public string VehicleName { get; set; } = string.Empty;
    }
}
