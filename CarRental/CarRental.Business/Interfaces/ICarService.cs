using CarRental.Business.DTOs.Car;

namespace CarRental.Business.Interfaces;

public interface ICarService
{
    List<GetCarDTO> GetCars();
    void Add (CreateCarDTO car);
    void Update (UpdateCarDTO car);
    void Delete(int id);
    GetCarDTO GetByBrand(string brand);
     
}
