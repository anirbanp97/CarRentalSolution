using Application.DTOs;
using Application.Interfaces;
using CarRentalSolution.Models;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalSolution.Controllers
{
    public class VehicleController : Controller
    {
        private readonly IVehicleService _vehicleService;

        public VehicleController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        public IActionResult Index()
        {
            var stock = _vehicleService.GetStock();
            return View(stock);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new VehicleViewModel());
        }

        [HttpPost]
        public IActionResult Register(VehicleViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            
            var success = true; 

            if (!success)
            {
                ModelState.AddModelError("", "Could not add vehicle info!");
                return View(model);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RequestVehicle(int vehicleId, int hours, int km)
        {
            var request = new RentRequestDto { VehicleID = vehicleId, Hours = hours, DistanceKm = km, UserId = 1 };
            var result = _vehicleService.CalculateRent('A', hours, km); // Simplified

            return View("RequestConfirm", result);
        }
    }
}
