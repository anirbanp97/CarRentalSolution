using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Utilities
{
    public static class Constants
    {
        // Roles
        public const string AdminRole = "Admin";
        public const string UserRole = "User";

        // Session / Cookie keys
        public const string SessionUserId = "UserId";
        public const string SessionUsername = "Username";
        public const string SessionRole = "UserRole";

        // Application level constants
        public const int MinBillingHours = 6;
        public const int DiscountThresholdHours = 80;
        public const double DiscountPercentage = 0.15;
    }
}
