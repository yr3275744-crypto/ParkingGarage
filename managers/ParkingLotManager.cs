using ParkingGarage.exceptions;
using ParkingGarage.interfaces;
using ParkingGarage.vehicles;
using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.managers
{
    class ParkingLotManager
    {
        private List<IPaymentable> _paymentTerminals = new List<IPaymentable>();
        
        private ILogger _logger;

        private List<Vehicle> _vehicles = new List<Vehicle>();

        private List<IOrderable> _orderables = new List<IOrderable>();

        private List<int> _orderNumbers = new List<int>();

        private int _nextId;

        private int _nextOrderNumber;

        public ParkingLotManager(IPaymentable paymentTerminal, ILogger logger)
        {
            _paymentTerminals.Add(paymentTerminal);
            _logger = logger;
        }
        public void AddPaymentTerminal(IPaymentable paymentTerminal)
        {
            _paymentTerminals.Add(paymentTerminal);
        }

        public Vehicle CreateVehicle()
        {
            Console.WriteLine("Enter a vehicle Type:");
            string? choice = Console.ReadLine();
            switch(choice)
            {
                case ("Car"):
                    Car newCar = new Car(_nextId);
                    _nextId++;
                    return newCar;
                case ("Disabled Vehicle"):
                    DisabledVehicle disabledVehicle = new DisabledVehicle(_nextId);
                    _nextId++;
                    return disabledVehicle;
                case ("Motorcycle"):
                    Motorcycle motorcycle = new Motorcycle(_nextId);
                    _nextId++;
                    return motorcycle;
                default:
                    throw new InCorrectVehicleType("Creat Vehicle Failed. Invalid vehicle type.");
            }
        }
        public void ReserveParkingSpace()
        {
            Vehicle vehicle = CreateVehicle();
            if (vehicle is IOrderable orderable)
            {
                orderable.order(_nextOrderNumber);
                _nextOrderNumber++;
                _orderables.Add(orderable);
            }
            else
            {
                //throw new IOrderableExcepyion("This type can not order");
                _logger.AddLog("Order Faild. This type can not order");
            }
        }
        public void VehicleEntry(Vehicle vehicle)
        {
            _vehicles.Add(vehicle);
            _logger.AddLog("Entery success");
        }
        public void RemoveVehicle(int id)
        {
            int? index = null;
            for(int i = 0; i < _vehicles.Count(); i++)
            {
                if (_vehicles[i].Id == id)
                {
                    index = i;
                }
            }
            if (index is not null)
            {
                int intIndex = (int)index;
                _vehicles.RemoveAt(intIndex);
                _logger.AddLog("Remove success");
            }
            else
            {
                _logger.AddLog("Id did not found");
            }
        }
    }
}
