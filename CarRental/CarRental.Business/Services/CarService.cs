using CarRental.Business.DTOs.Car;
using CarRental.Business.Interfaces;
using CarRental.Core.Entities;
using CarRental.Data.Contexts;
using System.ComponentModel.DataAnnotations;

namespace CarRental.Business.Services;

public class CarService : ICarService
{
    public void Add(CreateCarDTO car)
    {
        if (car.Brand.Trim() is null)
        {
            throw new ValidationException("Brand is required.");
        }
        if (car.Model.Trim() is null)
        {
            throw new ValidationException("Model is required.");
        }
        Car new_car = new()
        {
            Brand = car.Brand,
            Model = car.Model,
            Year=car.Year,
            DailyPrice=car.DailyPrice,
            Fuel=car.Fuel
        };
        CarRentalContext.Cars.Add(new_car);
    }

    public void Delete(int id)
    {
        Car deletecar = CarRentalContext.Cars.Where(c => c.Id == id).First();
        CarRentalContext.Cars.Remove(deletecar);
    }

    public List<Car> SearchByBrand(string searchBrand)
    {
        return CarRentalContext.Cars.Where(c => c.Brand.ToUpper() == searchBrand.ToUpper()).ToList();
    }

    public List<GetCarDTO> GetCars(int page, int size)
    {
        return CarRentalContext.Cars.Select(c => new GetCarDTO
        {
            Brand = c.Brand,
            Model = c.Model,
            Year = c.Year,
            Fuel = c.Fuel,
            DailyPrice = c.DailyPrice
        }).ToList();
    }

    public List<GetCarDTO> GetCars()
    {
        throw new NotImplementedException();
    }

    public void Update(int id,UpdateCarDTO car)
    {
        Car currentCar = CarRentalContext.Cars.Where(c => c.Id == id).First();
        currentCar.DailyPrice = car.DailyPrice;
        currentCar.IsInMaintenance = car.IsInMaintenance;
        Console.WriteLine("Deyisiklik ugurla oldu");

    }

    
    

    public void Update(UpdateCarDTO car)
    {
        throw new NotImplementedException();
    }

    public GetCarDTO GetByBrand(string brand)
    {
        throw new NotImplementedException();
    }
}
