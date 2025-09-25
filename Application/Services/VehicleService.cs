using Application.DTOs;
using Application.Interfaces;
using Domain.Services;
//using Microsoft.Office.Interop.Outlook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepo;
        private readonly RentCalculator _rentCalculator;

        public VehicleService(IVehicleRepository vehicleRepo)
        {
            _vehicleRepo = vehicleRepo;
            _rentCalculator = new RentCalculator();
        }

        public List<VehicleInfoDto> GetStock()
        {
            return _vehicleRepo.GetVehicleStock();
        }

        public RentResultDto CalculateRent(char vehicleClass, int hours, int km)
        {
            var totalCost = _rentCalculator.Calculate(vehicleClass, hours, km);

            return new RentResultDto
            {
                TotalHours = hours,
                TotalKm = km,
                TotalCost = totalCost,
                BaseCost = 0, 
                ExtraKmCost = 0,
                VehicleName = ""
            };
        }

        public bool RequestVehicle(RentRequestDto request)
        {
            var vehicle = _vehicleRepo.GetVehicleById(request.VehicleID);
            if (vehicle == null)
                throw new Exceptions.BusinessException("Vehicle not found!");

            return _vehicleRepo.DecrementVehicleStock(request.VehicleID);
        }
    }
}
