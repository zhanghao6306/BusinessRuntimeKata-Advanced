using System;
using System.Threading;
using System.Threading.Tasks;

namespace BusinessRuntimeKata.Advanced
{
    public static class AdvancedGuards
    {
        public static decimal NormalizeDiscount(decimal r)
        {
            // Accept either 0.1 or 10 => return fraction 0.1
            if (r > 1m) return r / 100m;
            return r;
        }
    }
}