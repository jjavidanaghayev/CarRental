using CarRental.Business.Interfaces;
using CarRental.Business.Services;

namespace CarRental.ConsoleApp.Controllers;

public class ReportController
{
    readonly IReportService _reportService;

    public ReportController()
    {
        _reportService = new ReportService();
    }

    public void GetAvailableCars(DateTime startDate, DateTime endDate)
    {
        var cars = _reportService.GetAvailableCars(startDate, endDate);

        if (cars.Count == 0)
        {
            Console.WriteLine("Secilen tarixlerde bos avtomobil yoxdur");
            return;
        }

        foreach (var car in cars)
        {
            Console.WriteLine($"ID: {car.Id}");
            Console.WriteLine($"Marka: {car.Brand}");
            Console.WriteLine($"Model: {car.Model}");
            Console.WriteLine($"Buraxilis ili: {car.Year}");
            Console.WriteLine($"Gunluk qiymet: {car.DailyPrice}");
            Console.WriteLine("-------------------------");
        }
    }
    public void GetTopCustomers()
    {
        var customers = _reportService.GetTopCustomers();

        if (customers.Count == 0)
        {
            Console.WriteLine("Icare melumati yoxdur");
            return;
        }

        foreach (var customer in customers)
        {
            Console.WriteLine($"Musteri ID: {customer.CustomerId}");
            Console.WriteLine($"Ad: {customer.Fullname}");
            Console.WriteLine($"Icare sayi: {customer.RentalCount}");
            Console.WriteLine("-------------------------");
        }
    }
    public void GetMonthlyIncome(int month, int year)
    {
        var income = _reportService.GetMonthlyIncome(month, year);

        Console.WriteLine($"Ay: {income.Month}/{income.Year}");
        Console.WriteLine($"Icare ve cərimə daxil olmaqla umumi gelir: {income.TotalIncome} AZN");
        Console.WriteLine($"Gecikme cerimesi: {income.Penalty} AZN");
    }
}