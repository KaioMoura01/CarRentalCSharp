using CarRental.Interfaces;

namespace CarRental.Services;

public class BrazilTaxServices : ITaxService
{
    public double Tax(double amount)
    {
        var taxValue = amount <= 100 ? 0.2 : 0.15;
        return taxValue * amount;
    }
}