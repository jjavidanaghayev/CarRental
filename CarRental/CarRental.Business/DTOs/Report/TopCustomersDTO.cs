namespace CarRental.Business.DTOs.Report;

public class TopCustomerDTO
{
    public int CustomerId { get; set; }
    public string Fullname { get; set; }
    public int RentalCount { get; set; }
}