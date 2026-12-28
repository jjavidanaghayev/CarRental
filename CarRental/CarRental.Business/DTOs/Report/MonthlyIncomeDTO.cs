namespace CarRental.Business.DTOs.Report;

public class MonthlyIncomeDTO
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal Penalty { get; set; }
}