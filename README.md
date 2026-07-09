# מערכת ניהול חניון עירוני

## מטרת המערכת:

מערכת לניהול חניון ציבורי המנהלת את מחזור החיים של רכב
בחניון, מרגע הכניסה עד היציאה, תוך תיעוד נתונים, חישוב תעריפים וגביית תשלומים.

## מבנה מחלקות

### abstract class Vehicle

שדות ו properties:

public int Id {get; set;}

public DateTime EntryTime {get; set;}

public DateTime ExitTime {get; set;}

:מתודות

public Vehicle(int id)

public void Enter()

public void exit()

public abstract int CalculateParkingPrice()

### Car : Vehicle, IOrderable

שדות ו properties:

public int OrderNumber { get; set; }

מתודות:

public Car(int id) : base(id)

public override int CalculateParkingPrice()

public void order(int orderNumber)

### DisabledVehicle : Vehicle, IOrderable

שדות ו properties:

public int OrderNumber { get; set; }

מתודות:

public DisabledVehicle(int id) : base(id)

public override int CalculateParkingPrice()

public void order(int orderNumber)

### Motorcycle : Vehicle

מתודות:

public Motorcycle(int id) : base(id)

public override int CalculateParkingPrice()

### CashTerminal : IPaymentable

(שדות ו properties:

public string TerminalType { get; })

מתודות:

public void pay();

### CreditTerminal : IPaymentable

(שדות ו properties:

public string TerminalType { get; })

מתודות:

public void pay();

### ConsoleLogger : ILogger

מתודות:

public void AddLog(string content);

### Class ParkingLotManager

שדות ו properties:

private int NextId;

private int NextOrderNumber;

(private List<IPaymentable> _paymentTerminals;)

private ILogger _logger;

(private List<Vehicle> _vehicles;)

private List<int> _orderNumbers;

List<IOrderable> orderables = new List<IOrderable>();

מתודות:

public ParkingLotManager(IPaymentable paymentTerminal, ILogger logger)

(public void AddPaymentTerminal(IPaymentable paymentTerminal))

public Vehicle CreateVehicle()

public void VehicleEntry(Vehicle vehicle)

public void ReserveParkingSpace()

public void RemoveVehicle()

### Program

מתודות:

static void ShowMenu()

static int GetIntChoice()

static void PlayChoiceAction()

static void Main()

## ממשקים

ILogger { public void AddLog(string content); }

IPaymentable { public void Pay(); }

IOrderable { public void order(int orderNumber); }