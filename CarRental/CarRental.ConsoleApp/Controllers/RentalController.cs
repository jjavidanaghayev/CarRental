namespace CarRental.ConsoleApp.Controllers;

using global::CarRental.Business.DTOs.Rental;
using global::CarRental.Business.Interfaces;
using global::CarRental.Business.Services;



public class RentalController
{
    readonly IRentalService _rentalService;

    public RentalController()
    {
        _rentalService = new RentalService();
    }

    public void CreateRental(int carId, int customerId, DateTime startDate, DateTime endDate)
    {
        CreateRentalDTO rental = new()
        {
            CarId = carId,
            CustomerId = customerId,
            StartDate = startDate,
            EndDate = endDate
        };

        _rentalService.CreateRental(rental);
    }
    public void CancelRental(int rentalId)
    {
        _rentalService.CancelRental(rentalId);
    }
    public void ReturnCar(int rentalId, DateTime actualReturnDate)
    {
        ReturnRentalDTO rental = new()
        {
            RentalId = rentalId,
            ActualReturnDate = actualReturnDate
        };

        _rentalService.ReturnCar(rental);
    }
    public void GetActiveRentals()
    {
        var rentals = _rentalService.GetActiveRentals();

        if (rentals.Count == 0)
        {
            Console.WriteLine("Aktiv icare yoxdur");
            return;
        }

        foreach (var rental in rentals)
        {
            Console.WriteLine($"Rental ID: {rental.Id}");
            Console.WriteLine($"Car ID: {rental.CarId}");
            Console.WriteLine($"Customer ID: {rental.CustomerId}");
            Console.WriteLine($"Baslama tarixi: {rental.StartDate:dd/MM/yyyy}");
            Console.WriteLine($"Bitme tarixi: {rental.EndDate:dd/MM/yyyy}");
            Console.WriteLine("-------------------------");
        }
    }
}