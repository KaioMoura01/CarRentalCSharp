namespace CarRental.Entities;

public class CarRental(DateTime startDate, DateTime endDate, Vehicle vehicle)
{
    public DateTime StartDate { get; set; } = startDate;
    public DateTime FinishDate { get; set; } = endDate;
    public Vehicle Vehicle { get; set; } = vehicle;
    public Invoice? Invoice { get; set; }
}