using CarRental.Business.DTOs.Report;
using CarRental.Business.Interfaces;
using CarRental.Core.Entities;
using CarRental.Core.Enums;
using CarRental.Data.Contexts;

namespace CarRental.Business.Services;

public class ReportService : IReportService
{
    public List<Car> GetAvailableCars(DateTime startDate, DateTime endDate)
    {
        var availableCars = CarRentalContext.Cars
            .Where(c => c.IsInMaintenance != true &&
                !CarRentalContext.Rentals.Any(r =>
                    r.CarId == c.Id &&
                    (r.Status == RentalStatus.Reserved ||
                     r.Status == RentalStatus.Active) &&
                    startDate.Date <= r.EndDate.Date &&
                    endDate.Date >= r.StartDate.Date))
            .ToList();

        return availableCars;
    }
    public List<TopCustomerDTO> GetTopCustomers()
    {
        var topCustomers = CarRentalContext.Rentals
            .Where(r => r.Status == RentalStatus.Active ||
                        r.Status == RentalStatus.Completed)
            .GroupBy(r => r.CustomerId)
            .Select(g => new TopCustomerDTO
            {
                CustomerId = g.Key,
                Fullname = CarRentalContext.Customers
                    .FirstOrDefault(c => c.Id == g.Key).Fullname,
                RentalCount = g.Count()
            })
            .OrderByDescending(c => c.RentalCount)
            .Take(3)
            .ToList();

        return topCustomers;
    }
    public MonthlyIncomeDTO GetMonthlyIncome(int month, int year)
    {
        decimal totalIncome = 0;
        decimal totalPenalty = 0;

        var rentals = CarRentalContext.Rentals
            .Where(r => r.Status == RentalStatus.Completed &&
                        r.ActualReturnDate.Month == month &&
                        r.ActualReturnDate.Year == year)
            .ToList();

        foreach (var rental in rentals)
        {
            var car = CarRentalContext.Cars.FirstOrDefault(c => c.Id == rental.CarId);

            if (car != null && car.DailyPrice.HasValue)
            {
                int days = (rental.EndDate.Date - rental.StartDate.Date).Days + 1;

                totalIncome += car.DailyPrice.Value * days;
                totalPenalty += rental.Penalty;
            }
        }

        return new MonthlyIncomeDTO
        {
            Month = month,
            Year = year,
            TotalIncome = totalIncome + totalPenalty,
            Penalty = totalPenalty
        };
    }
}