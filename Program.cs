using ParkingGarage.exceptions;
using ParkingGarage.interfaces;
using ParkingGarage.loggers;
using ParkingGarage.managers;
using ParkingGarage.payTerminales;
using ParkingGarage.vehicles;
using System;
namespace ParkingGarage;

class Program
{
    static void ShowMenu()
    {
        Console.WriteLine("Cooes one option:\n" +
            "1.Putting a car into the parking lot\n" +
            "2.Reserve a parking space\n" +
            "3.Removing a vehicle from the parking lot\n" +
            "4.Exit");
    }
    static int GetIntChoice(int min, int max)
    {
        string? choice = Console.ReadLine();
        if (int.TryParse(choice, out int intChoice) && intChoice > min && intChoice < max)
        {
            return intChoice;
        }
        else
        {
            throw new InvalidIntChoice($"Invalid choice. You must enter a number between {min} to {max}");
        }
    }

    static void PlayChoiceAction(int choice, ParkingLotManager parkingLotManager)
    {

        switch (choice)
        {
            case 1:
                Vehicle vehicle = parkingLotManager.CreateVehicle();
                parkingLotManager.VehicleEntry(vehicle);
                return;
            case 2:
                parkingLotManager.ReserveParkingSpace();
                return;
            case 3:
                int id = GetIntChoice(0, 100000000);
                parkingLotManager.RemoveVehicle(id);
                return;
        }
    }
    static void Main()
    {
        ILogger _logger = new ConsoleLogger();
        IPaymentable paymentable1 = new CashTerminal();
        IPaymentable paymentable2 = new CreditTerminal();
        ParkingLotManager parkingLotManager = new ParkingLotManager(paymentable1, _logger);
        parkingLotManager.AddPaymentTerminal(paymentable2);

        int optionsNumber = 4;
        int choice = 0;
        while (choice != 4)
        {
            ShowMenu();
            try
            {
                choice = GetIntChoice(1, optionsNumber);
                PlayChoiceAction(choice, parkingLotManager);
            }
            catch (NegativeHoursNumbers e)
            {
                _logger.AddLog(e.Message);
            }
            catch (InCorrectVehicleType e)
            {
                _logger.AddLog(e.Message);
            }
            catch (InvalidIntChoice e)
            {
                _logger.AddLog(e.Message);
            }
            catch (IOrderableExcepyion e)
            {
                _logger.AddLog(e.Message);
            }
        }

    }
}