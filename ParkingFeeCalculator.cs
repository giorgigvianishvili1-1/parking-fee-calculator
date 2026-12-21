// ============================================================
//  Parking Fee Calculator – დავალება (04 – Conditions)
// ============================================================
//  კოდი დაწერეთ პირდაპირ ამ ფაილში, ქვემოთ მონიშნულ ადგილებში.
//  ახალი პროექტის (.csproj) შექმნა საჭირო არ არის.
//
//  გაშვება (.NET 10 SDK):
//    1. ეს ფაილი ჩადეთ ცალკე, ცარიელ საქაღალდეში
//       (იქ .csproj ფაილი არ უნდა იყოს).
//    2. გახსენით ტერმინალი ამ საქაღალდეში.
//    3. შეამოწმეთ ვერსია:   dotnet --version   (უნდა იყოს 10.x)
//    4. გაუშვით:            dotnet run ParkingFeeCalculator.cs
// ============================================================

// ₾ სიმბოლო კონსოლში სწორად რომ გამოჩნდეს
Console.OutputEncoding = System.Text.Encoding.UTF8;


// 2. მონაცემების შეყვანა და შემოწმება int.TryParse()-ით

// 3. ტრანსპორტის სახელი და საათობრივი ტარიფი — switch expression

// 4. დაწყებული საათების დათვლა — %

// 5. ფასდაკლებები და დამატებითი პირობები — if / else, &&, ||, is

// 6. შედეგის დაბეჭდვა — String Interpolation

const decimal CAR_PRICE = 2.00m;
const decimal MOTORCYCLE_PRICE = 1.00m;
const decimal BUS_PRICE = 5.00m;
const decimal TRUCK_PRICE = 7.00m;
const decimal NIGHT_SERVICE_FEE = 3.00m;
const decimal MAX_DAILY_PRICE = 20.00m;

const int FREE_MINUTES = 15;
const int NIGHT_MINUTES = 720;
const int WEEKEND_DISCOUNT = 50;
const int REGULAR_DISCOUNT = 10;
const int ELECTRIC_DISCOUNT = 15;
const int MAX_DISCOUNT = 70;

decimal totalPrice = 0;
decimal subTotalPrice = 0;
decimal basePrice = 0;
decimal hourRate;

bool nightService;
bool dayType; // false - weekday true - weekend
int chargedHours = 0;
int totalDiscount = 0;
string vehicleName;

Console.Clear();

Console.Write("Vehicle Type (1-4): ");
if (!int.TryParse(Console.ReadLine(), out int carType))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}

if (carType < 1 || carType > 4)
{
    Console.WriteLine("Vehicle type must be between 1 and 4.");
    return;
}

Console.Write("Weekday (1-7): ");
if (!int.TryParse(Console.ReadLine(), out int dayOfWeek))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}

if (dayOfWeek < 1 || dayOfWeek > 7)
{
    Console.WriteLine("Weekday must be between 1 and 7.");
    return;
}

Console.Write("Parking Duration (minutes): ");
if (!int.TryParse(Console.ReadLine(), out int parkingTime))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}

if (parkingTime < 1 || parkingTime > 1440)
{
    Console.WriteLine("Parking duration must be between 1 and 1440 minutes.");
    return;
}

Console.Write("Regular Customer (1-Yes, 0-No): ");
if (!int.TryParse(Console.ReadLine(), out int isRegularCustomer))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}

if (isRegularCustomer != 0 && isRegularCustomer != 1)
{
    Console.WriteLine("Regular customer value must be 1 or 0.");
    return;
}

Console.Write("Electric Vehicle (1-Yes, 0-No): ");
if (!int.TryParse(Console.ReadLine(), out int isElectric))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}

if (isElectric != 0 && isElectric != 1)
{
    Console.WriteLine("Electric vehicle value must be 1 or 0.");
    return;
}
Console.Clear();
Console.WriteLine();

// ცვლადების შევსება
dayType = dayOfWeek is (6 or 7);
hourRate = carType switch
{
    1 => CAR_PRICE,
    2 => MOTORCYCLE_PRICE,
    3 => BUS_PRICE,
    4 => TRUCK_PRICE,
    _ => 0m,
};

vehicleName = carType switch
{
    1 => "Car",
    2 => "Motorcycle",
    3 => "Bus",
    4 => "Truck",
    _ => "Unknown",
};
nightService = parkingTime > NIGHT_MINUTES;

// ფასდაკლებებს ვითვლით

totalDiscount += dayType ? WEEKEND_DISCOUNT : 0; // +50
totalDiscount += isRegularCustomer == 1 ? REGULAR_DISCOUNT : 0; // +10
if (isElectric == 1 && carType is not (3 or 4))
{
    totalDiscount += ELECTRIC_DISCOUNT;
}
if (totalDiscount > MAX_DISCOUNT)
    totalDiscount = MAX_DISCOUNT; // გადამოწმება არის თუ არა 70ზე მეტი

// რამდენიხანი იდგა ვითვლით
if (parkingTime <= FREE_MINUTES)
{
    chargedHours = 0;
}
else
{
    chargedHours += parkingTime / 60;
    if (parkingTime % 60 != 0)
    {
        chargedHours++;
    }
}

// რა დაუჯდა ვითვლით

basePrice = chargedHours * hourRate;

// ვიგებთ ფასდაკლებით და ღამის მომსახურების ფასით

subTotalPrice = basePrice + (nightService ? NIGHT_SERVICE_FEE : 0);
totalPrice = subTotalPrice - (subTotalPrice / 100 * totalDiscount); // (basePrice + nightPrice) - ფასდაკლება
if (totalPrice > MAX_DAILY_PRICE)
    totalPrice = MAX_DAILY_PRICE;

// ვუწერთ მომხმარებელს ინფორმაციას

Console.WriteLine(
    $"\nVehicle Type: {carType},\nWeekday: {dayOfWeek},\nParking Duration: {parkingTime} minutes,\nRegular Customer: {isRegularCustomer},\nElectric Vehicle: {isElectric}\n\n"
);

Console.WriteLine($"Vehicle: {vehicleName}");
Console.WriteLine(dayType ? "Day Type: Weekend" : "Day Type: Weekday");
Console.WriteLine($"Charged Hours: {chargedHours}");
Console.WriteLine();
if (chargedHours < 1)
{
    Console.WriteLine($"parking is FREE");
}
else
{
    Console.WriteLine($"Base Price: {basePrice:F2} ₾");
    if (nightService)
        Console.WriteLine($"Night Service Fee: {NIGHT_SERVICE_FEE:F2} ₾");
    Console.WriteLine($"Total Discount: {totalDiscount}%");
    Console.WriteLine();
    Console.WriteLine($"Final Price: {totalPrice:F2} ₾");
    Console.WriteLine();
}
