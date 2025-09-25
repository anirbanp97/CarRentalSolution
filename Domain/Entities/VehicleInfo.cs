using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class VehicleInfo
    {
        public int RegisterID { get; set; }
        public int VehicleID { get; set; }
        public int NumberOfVehicle { get; set; }

        // Navigation property (optional)
        public Vehicle? Vehicle { get; set; }
    }
}
