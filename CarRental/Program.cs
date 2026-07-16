using CarRental.Entities;
using CarRental.Misc;
using CarRental.Services;

Console.WriteLine("Enter rental car");
Vehicle model = new(Utils.ReadConsoleString("CarModel: "));
var start = Utils.ReadConsoleDate("Pickup (dd/MM/yyyy) hh:mm: ");
var end = Utils.ReadConsoleDate("Return (dd/MM/yyyy) hh:mm: ");
var hour = Utils.ReadConsoleDouble("Enter price per hour: ");
var day = Utils.ReadConsoleDouble("Enter price per day: ");

CarRental.Entities.CarRental carRental = new(start, end, model);
RentalService rentalService = new(hour, day, new BrazilTaxServices());
rentalService.ProcessInvoice(carRental);

Console.WriteLine("\nINVOICE: ");
Console.WriteLine(carRental.Invoice);