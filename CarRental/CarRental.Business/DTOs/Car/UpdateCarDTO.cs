namespace CarRental.Business.DTOs.Car;

public class UpdateCarDTO
{
    public int Id { get; set; }
    public decimal? DailyPrice { get; set; }
    public bool? IsInMaintenance { get; set; }
}
