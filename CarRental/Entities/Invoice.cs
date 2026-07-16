using System.Globalization;
using System.Text;
using CarRental.Misc;

namespace CarRental.Entities;

public class Invoice
{
    private double BasicPayment { get; set; }
    private double Tax { get; set; }
    private double TotalPayment => BasicPayment + Tax;

    public Invoice(double basicPayment, double tax)
    {
        BasicPayment = basicPayment;
        Tax = tax;
    }
    
    public Invoice(){}
    
    public override string ToString()
    {
        StringBuilder sb = new();

        sb.AppendLine(string.Concat("BasicPayment: ", Utils.FormatMoney(BasicPayment)));
        sb.AppendLine(string.Concat("Tax: ", Utils.FormatMoney(Tax)));
        sb.AppendLine(string.Concat("TotalPayment: ", Utils.FormatMoney(TotalPayment)));
        
        return sb.ToString();
    }
}