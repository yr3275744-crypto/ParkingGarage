using ParkingGarage.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.loggers
{
    class ConsoleLogger : ILogger
    {
        public void AddLog(string content)
        {
            Console.WriteLine(content);
        }
    }
}
