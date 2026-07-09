using ParkingGarage.exceptions;
using ParkingGarage.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.vehicles
{
    class DisabledVehicle : Vehicle, IOrderable
    {
        public int OrderNumber { get; set; }
        public DisabledVehicle(int id) : base(id)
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
            return intHours * 5;
        }
        public void order(int orderNumber)
        {
            OrderNumber = orderNumber;
        }
    }
}
