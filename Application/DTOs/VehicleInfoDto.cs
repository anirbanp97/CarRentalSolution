using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class VehicleInfoDto
    {
        public int RegisterID { get; set; }
        public int VehicleID { get; set; }
        public string VehicleName { get; set; } = string.Empty;
        public char VehicleType { get; set; }
        public int NumberOfVehicle { get; set; }
    }
}
