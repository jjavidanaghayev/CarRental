using CarRental.Business.DTOs.Rental;
using CarRental.Core.Entities;

namespace CarRental.Business.Interfaces;

public interface IRentalService
{
    void CreateRental(CreateRentalDTO dto);

    void CancelRental(int rentalId);

    void ReturnCar(ReturnRentalDTO dto);

    List<Rental> GetActiveRentals();
}
