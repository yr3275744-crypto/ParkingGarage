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
    class InCorrectVehicleType : Exception
    {
        public InCorrectVehicleType(string message) : base(message)
        {

        }
    }
    class InvalidIntChoice : Exception
    {
        public InvalidIntChoice(string message) : base(message)
        {

        }
    }
    class IOrderableExcepyion : Exception
    {
        public IOrderableExcepyion(string message) : base(message)
        {

        }
    }
}
