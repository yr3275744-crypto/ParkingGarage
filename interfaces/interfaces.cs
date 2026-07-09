using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarage.interfaces;

interface ILogger { public void AddLog(string content); }

interface IPaymentable { public void Pay(); }

interface IOrderable { public void order(int orderNumber); }
