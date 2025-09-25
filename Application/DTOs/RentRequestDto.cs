using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class RentRequestDto
    {
        public int VehicleID { get; set; }
        public int UserId { get; set; }
        public int Hours { get; set; }
        public int DistanceKm { get; set; }
    }
}
