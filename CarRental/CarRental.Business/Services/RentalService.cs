using CarRental.Business.DTOs.Rental;
using CarRental.Business.Interfaces;
using CarRental.Core.Entities;
using CarRental.Core.Enums;
using CarRental.Data.Contexts;

namespace CarRental.Business.Services;

public class RentalService : IRentalService
{
    public void CancelRental(int rentalId)
    {
        var rental = CarRentalContext.Rentals.FirstOrDefault(r => r.Id == rentalId);

        if (rental == null)
        {
            Console.WriteLine("Bele rezervasiya movcud deyil");
            return;
        }

        if (rental.Status != RentalStatus.Reserved)
        {
            Console.WriteLine("Bu rezervasiya legv edile bilmez");
            return;
        }

        if (rental.StartDate.Date <= DateTime.Today)
        {
            Console.WriteLine("Baslama tarixi catdigi ucun rezervasiya legv edile bilmez");
            return;
        }

        rental.Status = RentalStatus.Canceled;

        Console.WriteLine("Rezervasiya ugurla legv edildi");
    }

    public void CreateRental(CreateRentalDTO dto)
    {



        var car = CarRentalContext.Cars.FirstOrDefault(c => c.Id == dto.CarId);

        if (car == null)
        {
            Console.WriteLine("Bele avtomobil movcud deyil");
            return;
        }

        var customer = CarRentalContext.Customers.FirstOrDefault(c => c.Id == dto.CustomerId);

        if (customer == null)
        {
            Console.WriteLine("Bele musteri movcud deyil");
            return;
        }

        if (car.IsInMaintenance == true)
        {
            Console.WriteLine("Avtomobil temirde oldugu ucun rezerv edile bilmez");
            return;
        }

        if (dto.StartDate.Date < DateTime.Today || dto.EndDate.Date <= dto.StartDate.Date)
        {
            Console.WriteLine("Tarixleri duzgun daxil edin");
            return;
        }

        bool isReserved = CarRentalContext.Rentals.Any(r =>
            r.CarId == dto.CarId &&
            (r.Status == RentalStatus.Reserved || r.Status == RentalStatus.Active) &&
            dto.StartDate.Date <= r.EndDate.Date &&
            dto.EndDate.Date >= r.StartDate.Date);

        if (isReserved)
        {
            Console.WriteLine("Bu avtomobil secilen tarixlerde rezerv edilib");
            return;
        }

        Rental rental = new()
        {
            CarId = dto.CarId,
            CustomerId = dto.CustomerId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = RentalStatus.Reserved,
            Penalty = 0
        };

        CarRentalContext.Rentals.Add(rental);

        Console.WriteLine("Rezerv ugurla yaradildi");
    }



    public List<Rental> GetActiveRentals()
    {
        foreach (var rental in CarRentalContext.Rentals)
        {
            if (rental.Status == RentalStatus.Reserved &&
                rental.StartDate.Date <= DateTime.Today)
            {
                rental.Status = RentalStatus.Active;
            }
        }

        var activeRentals = CarRentalContext.Rentals
            .Where(r => r.Status == RentalStatus.Active)
            .ToList();

        return activeRentals;
    }

    public void ReturnCar(ReturnRentalDTO dto)
    {
        var rental = CarRentalContext.Rentals.FirstOrDefault(r => r.Id == dto.RentalId);

        if (rental == null)
        {
            Console.WriteLine("Bele icare movcud deyil");
            return;
        }

        if (rental.Status == RentalStatus.Reserved && rental.StartDate.Date <= DateTime.Today)
        {
            rental.Status = RentalStatus.Active;
        }

        if (rental.Status != RentalStatus.Active)
        {
            Console.WriteLine("Bu avtomobil aktiv icarede deyil");
            return;
        }

        if (dto.ActualReturnDate.Date < rental.StartDate.Date ||
            dto.ActualReturnDate.Date > DateTime.Today)
        {
            Console.WriteLine("Qaytarilma tarixini duzgun daxil edin");
            return;
        }

        int lateDays = 0;

        if (dto.ActualReturnDate.Date > rental.EndDate.Date)
        {
            lateDays = (dto.ActualReturnDate.Date - rental.EndDate.Date).Days;
        }

        rental.ActualReturnDate = dto.ActualReturnDate;
        rental.Penalty = lateDays * 30;
        rental.Status = RentalStatus.Completed;

        Console.WriteLine("Avtomobil ugurla geri qebul edildi");
        Console.WriteLine($"Gecikme gunu: {lateDays}");
        Console.WriteLine($"Cerime: {rental.Penalty} AZN");
    }
}
