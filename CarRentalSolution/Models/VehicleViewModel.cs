using System.ComponentModel.DataAnnotations;

namespace CarRentalSolution.Models
{
    public class VehicleViewModel
    {
        [Required]
        public int VehicleID { get; set; }

        [Required]
        public int NumberOfVehicle { get; set; }
    }
}
