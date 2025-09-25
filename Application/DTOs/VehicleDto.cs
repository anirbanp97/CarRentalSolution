using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class VehicleDto
    {
        public int VehicleID { get; set; }
        public string VehicleName { get; set; } = "";
        public char VehicleType { get; set; }
    }
}
