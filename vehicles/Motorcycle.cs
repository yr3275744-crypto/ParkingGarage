using ParkingGarage.exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.vehicles
{
    class Motorcycle : Vehicle
    {
        public Motorcycle(int id) : base(id)
        {

        }
        public override int CalculateParkingPrice()
        {
            double hours = (ExitTime - EntryTime).TotalHours;
            if (hours < 0)
            {
                throw new NegativeHoursNumbers("Negative number of hours");
            }
            int intHours = (int)hours;
            if (hours > intHours)
            {
                intHours++;
            }
            return intHours * 8;
        }
    }
}
