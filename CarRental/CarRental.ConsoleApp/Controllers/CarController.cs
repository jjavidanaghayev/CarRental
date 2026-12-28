using CarRental.Business.DTOs.Car;
using CarRental.Business.Interfaces;
using CarRental.Business.Services;
using CarRental.Core.Enums;

namespace CarRental.ConsoleApp.Controllers;

public class CarController
{
    readonly ICarService _carService;
    public CarController()
    {
        _carService = new CarService();
    }
    public  void Add( 
        string brand,
        string model,
        int year,
        decimal dailyprice,
        int fueltype)
    {
        CreateCarDTO car = new()
        {
            Brand = brand,
            Model = model,
            Year = year,
            DailyPrice = dailyprice,
            Fuel = (FuelType)fueltype
        };
        _carService.Add(car);

       
    }
    public void GetAll()
    {
        var cars = _carService.GetCars();
        foreach (var car in cars)
        {
            Console.WriteLine($" Id: {car.Id} Brand {car.Brand}");
        }
    }

}
