using ParkingGarage.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.vehicles;

class Car : Vehicle, IOrderable
{
    public int OrderNumber { get; set; }
    public Car(int id) : base(id)
    {

    }
    public override int CalculateParkingPrice()
    {
        double hours = (ExitTime - EntryTime).TotalHours;
        double minut = 
    }
}
