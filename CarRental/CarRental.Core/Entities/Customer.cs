namespace CarRental.Core.Entities;

public class Customer:BaseEntity
{
    private static int _count = 1;
    public Customer()
    {
        Id = _count++;
    }
    public string Fullname { get; set; } = null!;
    public DateTime BirthDay { get; set; }
    public long Number { get; set; }
    public object CustomerId { get; set; }
    public object RentalCount { get; set; }
}
