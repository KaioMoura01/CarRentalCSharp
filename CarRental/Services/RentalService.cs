using CarRental.Interfaces;

namespace CarRental.Services;

public class RentalService(double pricePerHour, double pricePerDay, ITaxService taxService)
{
    private double PricePerHour { get; set; } = pricePerHour;
    private double PricePerDay { get; set; } = pricePerDay;
    public ITaxService TaxService { get; set; } =  taxService;

    private double CalculateBasicPayment(TimeSpan duration)
    {
        if (duration.TotalHours <= 12d)
        {
            return PricePerHour * Math.Ceiling(duration.TotalHours);
        }
        
        return PricePerDay * Math.Ceiling(duration.TotalDays);
    }

    public void ProcessInvoice(Entities.CarRental carRental)
    {
        var duration  = carRental.FinishDate.Subtract(carRental.StartDate);
        var basicPayment = CalculateBasicPayment(duration);
        var tax = TaxService.Tax(basicPayment);
        
        carRental.Invoice = new(basicPayment, tax);
        
    }
}