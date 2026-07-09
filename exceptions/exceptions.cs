using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.exceptions
{
    class NegativeHoursNumbers : Exception
    {
        public NegativeHoursNumbers(string message) : base(message)
        {

        }
    }
}
