using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.vehicles;

abstract class Vehicle
{
    public int Id { get; set; }
    public DateTime EntryTime { get; set; }
    public DateTime ExitTime { get; set; }
    public Vehicle(int id)
    {
        Id = id;
    }

    public void Enter()
    {
        EntryTime = DateTime.Now;
    }

    public void exit()
    {
        ExitTime = DateTime.Now;
    }

    public abstract int CalculateParkingPrice();

}
