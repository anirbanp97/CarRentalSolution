using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services
{
    public class RentCalculator
    {
        public int Calculate(char vehicleClass, int hours, int km)
        {
            // ✅ Rule 1: Minimum 6 hours billing
            if (hours < 6)
                hours = 6;

            // ✅ Tariff table
            int ratePerHour = vehicleClass switch
            {
                'A' => 170,
                'B' => 105,
                'C' => 70,
                _ => 0
            };

            int freeKm = vehicleClass switch
            {
                'A' => 15,
                'B' => 12,
                'C' => 10,
                _ => 0
            };

            // ✅ Cost calculation
            int baseCost = ratePerHour * hours;
            int extraKm = Math.Max(0, km - freeKm * hours);
            int kmCost = extraKm * 12;

            int total = baseCost + kmCost;

            // ✅ Discount if booking > 80 hours
            if (hours > 80)
                total = (int)(total * 0.85); // 15% discount

            return total;
        }
    }
}
