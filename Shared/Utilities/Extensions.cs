using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Utilities
{
    public static class Extensions
    {
        // String Extension → Null or Empty check
        public static bool IsNullOrEmpty(this string? value)
        {
            return string.IsNullOrEmpty(value);
        }

        // Int Extension → Safe parse
        public static int ToInt(this string? value, int defaultValue = 0)
        {
            return int.TryParse(value, out int result) ? result : defaultValue;
        }

        // DateTime Extension → Format date
        public static string ToDisplayDate(this DateTime dateTime)
        {
            return dateTime.ToString("dd-MMM-yyyy");
        }
    }
}
