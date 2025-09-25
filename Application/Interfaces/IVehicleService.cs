using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IVehicleService
    {
        List<VehicleInfoDto> GetStock();
        RentResultDto CalculateRent(char vehicleClass, int hours, int km);
        //bool RequestVehicle(int vehicleId, int hours, int km, int userId);
        public bool RequestVehicle(RentRequestDto request);

    }
}
