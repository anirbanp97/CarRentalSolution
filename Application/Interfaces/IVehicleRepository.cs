using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IVehicleRepository
    {
        List<VehicleDto> GetVehicleList();
        List<VehicleInfoDto> GetVehicleStock();
        VehicleDto? GetVehicleById(int vehicleId);
        bool AddVehicleInfo(int vehicleId, int number);
        bool UpdateVehicleInfo(int registerId, int number);
        bool DeleteVehicleInfo(int registerId);
        bool DecrementVehicleStock(int vehicleId);
    }
}
