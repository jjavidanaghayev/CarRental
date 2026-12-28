using CarRental.Business.DTOs.Report;
using CarRental.Core.Entities;

namespace CarRental.Business.Interfaces;

public interface IReportService
{
    List<Car> GetAvailableCars(DateTime startDate, DateTime endDate);
    List<Customer> GetTopCustomers();
    MonthlyIncomeDTO GetMonthlyIncome(int month, int year);
}
