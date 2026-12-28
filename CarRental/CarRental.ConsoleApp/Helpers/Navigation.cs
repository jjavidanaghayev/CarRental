using CarRental.Business.DTOs.Car;
using CarRental.Business.Services;
using CarRental.ConsoleApp.Controllers;
using CarRental.ConsoleApp.Enums;
using CarRental.Core.Entities;
using CarRental.Core.Enums;
using CarRental.Data.Contexts;
using Microsoft.VisualBasic;
using System.Reflection.Metadata;

namespace CarRental.ConsoleApp.Helpers;

internal static partial class Navigation
{
    #region CarOptions
    public static void CarOptions()
    {
        CarController carController = new CarController();
        CarService carservice = new();
        while (true)
        {
            Console.WriteLine("Avtomobil menyusu:");
            Console.WriteLine("1.Siyahi");
            Console.WriteLine("2.Yarat");
            Console.WriteLine("3.Deyish");
            Console.WriteLine("4.Sil");
            Console.WriteLine("5.Axtaris(markaya gore)");
            Console.WriteLine("0.Chixish");

            int car_menu;
            bool result = int.TryParse(Console.ReadLine(), out car_menu);
            if (result)

            {
                switch (car_menu)
                {
                    case (int)CarMenu.List:
                        Console.WriteLine("Avtomobil siyahisi");
                        carController.GetAll();
                        break;
                    case (int)CarMenu.Add:
                        Console.WriteLine("Brendi elave edin");
                        string? brand = Console.ReadLine();
                        Console.WriteLine("Marka elave edin");
                        string? model = Console.ReadLine();
                    year: Console.WriteLine("Il daxl edin");
                        int year;
                        result = int.TryParse(Console.ReadLine(), out year);
                        if (!result)
                        {
                            Console.WriteLine("Duzgun il daxil edin");
                            goto year;
                        }
                        if (year<1950 || year>DateTime.Now.Year)
                        {
                            Console.WriteLine("Real ili daxil edin");
                            goto year;
                        }
                    price: Console.WriteLine("Gunluk qiymetii daxil edin");
                        decimal price;
                        result = decimal.TryParse(Console.ReadLine(), out price);
                        if (!result)
                        {
                            Console.WriteLine("Dogru qiymet daxil edin");
                            goto price;
                        }
                    fuel: Console.WriteLine("Yanacaq novunu secin");
                        var count = 1;
                        foreach (var item in Enum.GetNames<FuelType>())
                        {
                            Console.WriteLine(count+"-"+item);
                            count++;
                        }
                        int fuel;
                        result = int.TryParse(Console.ReadLine(), out fuel);
                        if (!result)
                        {
                            Console.WriteLine("Dogru yanacaq novu daxil edin");
                            goto fuel;
                        }
                        if (fuel<1 ||fuel>4)
                        {
                            Console.WriteLine("Verilmis yanacaqnovunu duzgun secin");
                            goto fuel;
                        }
                        carController.Add(brand, model, year, price, fuel);
                        Console.WriteLine("Masin ugurla elave olundu");

                        break;
                    case (int)CarMenu.Update:
                      currentid :Console.WriteLine("Yenilemek istediyiniz masinin idsini daxil edin");
                        int currentid;
                        result = int.TryParse(Console.ReadLine(), out currentid);
                        if (currentid>CarRentalContext.Cars.Count||currentid==0)
                        {
                            Console.WriteLine("Deyisilecek idni duzgun daxil edin");
                            goto currentid;
                        }

                        Console.WriteLine("Yeni qiymeti daxil edin zehmet olmasa");
                    daily_price_update:
                        decimal dailyPrice;
                        result = decimal.TryParse(Console.ReadLine(), out dailyPrice);
                        if (!result)
                        {
                            Console.WriteLine("Zehmet olmasa kecerli qiymet daxil edin");
                            goto daily_price_update;
                        }
                        if (dailyPrice<0)
                        {
                            Console.WriteLine("Qiymet menfi ola bilmez");
                            goto daily_price_update;
                        }
                    repairorunder:
                        Console.WriteLine("Secim edin zehmet olamsa ");
                        Console.WriteLine("1.Temire gonder");
                        Console.WriteLine("2.Temir bitib");
                        int status;
                        result = int.TryParse(Console.ReadLine(), out status);

                        if (!result || (status != 1 && status != 2))
                        {
                            Console.WriteLine("Duzgun secim edin");
                            goto repairorunder;
                        }
                        UpdateCarDTO updateCarDTO = new()
                        {
                            DailyPrice = dailyPrice,
                            IsInMaintenance=status==1 ? true:false
                        };
                        carservice.Update(status, updateCarDTO);
                        break;
                    case (int)CarMenu.Delete:
                       currentid_delete :Console.WriteLine("Silmek istediyiniz masinin idsini daxil edin");
                        int currentid_delete;
                        result = int.TryParse(Console.ReadLine(), out currentid_delete);
                        if (currentid_delete > CarRentalContext.Cars.Count || currentid_delete == 0)
                        {
                            Console.WriteLine("Deyisilecek idni duzgun daxil edin");
                            goto currentid_delete;
                        }

                        break;
                    case (int)CarMenu.Search:
                    
                        Console.WriteLine("Axtarmaq istediyiniz markani daxil edin");
                        string search_word = Console.ReadLine();

                        List<Car> cars = carservice.SearchByBrand(search_word);

                        if (cars.Count == 0)
                        {
                            Console.WriteLine("Bu markada avtomobil tapilmadi");
                        }
                        else
                        {
                            foreach (var car in cars)
                            {
                                Console.WriteLine($"{car.Id} - {car.Brand} - {car.Model} - {car.Year} - {car.DailyPrice}");
                            }
                        }
                        
                        break;
                    case (int)CarMenu.Exit:
                        Console.WriteLine("Exit");
                        return;
                        

                    default:
                        Console.WriteLine("Menyuya uygun eded secin!");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Zehmet olmasa formata uygun qeyd edin!");
            }
        }

    }
    #endregion
    #region Customer
    public static void CustomerManagement()

    {
        CustomerController customerController = new();
        while (true)
        {
            Console.WriteLine("Musteri menyusu");
            Console.WriteLine("1.Musteri siyahisi");
            Console.WriteLine("2.Yeni msuteri qeydiyyati");
            Console.WriteLine("0.Chixish");
            int customer_menu;
            bool result = int.TryParse(Console.ReadLine(), out customer_menu);
            if (result)
            {
                switch (customer_menu)
                {
                    case (int)CustomerMenu.AllCustomers:
                        Console.WriteLine("Musteri siyahisi");
                        customerController.GetAll();
                        break;

                    case (int)CustomerMenu.RegisterCustomer:
                        Console.WriteLine("Yeni musteri qeydiyyati");
                        Console.WriteLine("Musterinin adini ve soyadini daxil edin");
                        string? fullname = Console.ReadLine();
                    birthday:
                        Console.WriteLine("Dogum tarixinizi daxil edin (dd.MM.yyyy)");

                        DateTime birthDate;
                        result = DateTime.TryParse(Console.ReadLine(), out birthDate);

                        if (!result)
                        {
                            Console.WriteLine("Duzgun tarix daxil edin");
                            goto birthday;
                        }
                    number:
                        Console.WriteLine("Nomrenizi daxil edin (994XXXXXXXXX)");

                        long number;
                        result = long.TryParse(Console.ReadLine(), out number);

                        if (!result || number.ToString().Length != 12)
                        {
                            Console.WriteLine("Duzgun nomre daxil edin");
                            goto number;
                        }

                        if (CarRentalContext.Customers.Any(c => c.Number == number))
                        {
                            Console.WriteLine("Bu nomre artiq movcuddur");
                            goto number;
                        }
                        customerController.NewCustomerAdd(fullname, birthDate, number);
                        Console.WriteLine("Musteri ugurla elave olundu");
                        break;

                    case (int)CustomerMenu.Exit:
                        Console.WriteLine("Exit");
                        return;



                    default:
                        Console.WriteLine("Menyuya uygun eded secin!");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Zehmet olmasa formata uygun qeyd edin!");
            }
        }
    }
    #endregion
    #region Rental
    public  static void Rental()
    {
        while (true)
        {
            RentalController rentalController = new RentalController();
            Console.WriteLine("Rent menyusu:");
            Console.WriteLine("1.Rezerv etmek");
            Console.WriteLine("2.Legv etme");
            Console.WriteLine("3.Bitiris");
            Console.WriteLine("4.Aktiv icareler");
            Console.WriteLine("0.Chixish");
            int rental_menu;
            bool result = int.TryParse(Console.ReadLine(), out rental_menu);
            if (result)
            {
                switch (rental_menu)
                {
                    case (int)RentalMenu.Reserved:
                        Console.WriteLine("Avtomobil ID daxil edin");
                        int carId;
                        result = int.TryParse(Console.ReadLine(), out carId);

                        if (!result)
                        {
                            Console.WriteLine("Duzgun ID daxil edin");
                            break;
                        }

                        Console.WriteLine("Musteri ID daxil edin");
                        int customerId;
                        result = int.TryParse(Console.ReadLine(), out customerId);

                        if (!result)
                        {
                            Console.WriteLine("Duzgun ID daxil edin");
                            break;
                        }

                        Console.WriteLine("Baslama tarixini daxil edin (gun/ay/il)");
                        DateTime startDate;
                        result = DateTime.TryParse(Console.ReadLine(), out startDate);

                        if (!result || startDate.Date < DateTime.Today)
                        {
                            Console.WriteLine("Baslama tarixi bugun ve ya gelecek tarix olmalidir");
                            break;
                        }

                        Console.WriteLine("Bitme tarixini daxil edin (gun/ay/il)");
                        DateTime endDate;
                        result = DateTime.TryParse(Console.ReadLine(), out endDate);

                        if (!result || endDate.Date <= startDate.Date)
                        {
                            Console.WriteLine("Bitme tarixi baslama tarixinden sonra olmalidir");
                            break;
                        }

                        rentalController.CreateRental(carId, customerId, startDate, endDate);
                        break;
                    case (int)RentalMenu.Cancelled:
                        Console.WriteLine("Legv etmek istediyiniz rezervasiyanin ID-sini daxil edin");

                        int rentalId;
                        result = int.TryParse(Console.ReadLine(), out rentalId);

                        if (!result)
                        {
                            Console.WriteLine("Duzgun ID daxil edin");
                            break;
                        }

                        rentalController.CancelRental(rentalId);
                        break;
                    case (int)RentalMenu.Return:
                        Console.WriteLine("Icare ID daxil edin");

                        int rental_Id;
                        result = int.TryParse(Console.ReadLine(), out rental_Id);

                        if (!result)
                        {
                            Console.WriteLine("Duzgun ID daxil edin");
                            break;
                        }

                        Console.WriteLine("Faktiki qaytarilma tarixini daxil edin (gun/ay/il)");

                        DateTime actualReturnDate;
                        result = DateTime.TryParse(Console.ReadLine(), out actualReturnDate);

                        if (!result || actualReturnDate.Date > DateTime.Today)
                        {
                            Console.WriteLine("Qaytarilma tarixini duzgun daxil edin");
                            break;
                        }

                        rentalController.ReturnCar(rental_Id, actualReturnDate);
                        break;
                    case (int)RentalMenu.AllRentals:
                        rentalController.GetActiveRentals();
                        break;
                    case (int)RentalMenu.Exit:
                   
                        Console.WriteLine("Exit");
                        return;
                   
                    default:
                        Console.WriteLine("Menyuya uygun eded secin!");
                        break;
                     
                }
            }
            else
            {
                Console.WriteLine("Menyuya uygun eded secin!");
            }
        }
    }

    #endregion
    public static void Report()
    {
        ReportController reportController = new ReportController();
        while (true)
        {
            Console.WriteLine("Hesabatlar:");
            Console.WriteLine("1.Bos avtomobiller");
            Console.WriteLine("2.En cox icare eden 3 musteri");
            Console.WriteLine("3.Geir");
            Console.WriteLine("0.Chixish");
            int report_menu;
            bool result = int.TryParse(Console.ReadLine(), out report_menu);
            if (result)
            {
                switch (report_menu)
                {
                    case (int)ReportMenu.AvailableCars:
                        Console.WriteLine("Baslama tarixini daxil edin (gun/ay/il)");

                        DateTime startDate;
                        result = DateTime.TryParse(Console.ReadLine(), out startDate);

                        if (!result || startDate.Date < DateTime.Today)
                        {
                            Console.WriteLine("Duzgun baslama tarixi daxil edin");
                            break;
                        }

                        Console.WriteLine("Bitme tarixini daxil edin (gun/ay/il)");

                        DateTime endDate;
                        result = DateTime.TryParse(Console.ReadLine(), out endDate);

                        if (!result || endDate.Date <= startDate.Date)
                        {
                            Console.WriteLine("Duzgun bitme tarixi daxil edin");
                            break;
                        }

                        reportController.GetAvailableCars(startDate, endDate);
                        break;
                    case (int)ReportMenu.TopCustomer:
                        reportController.GetTopCustomers();
                        break;
                    case (int)ReportMenu.MonthlyIncome:
                        Console.WriteLine("Ay daxil edin");
                        int month;
                        result = int.TryParse(Console.ReadLine(), out month);

                        if (!result || month < 1 || month > 12)
                        {
                            Console.WriteLine("Ay duzgun daxil edilmeyib");
                            break;
                        }

                        Console.WriteLine("Il daxil edin");
                        int year;
                        result = int.TryParse(Console.ReadLine(), out year);

                        if (!result || year < 1)
                        {
                            Console.WriteLine("Il duzgun daxil edilmeyib");
                            break;
                        }

                        reportController.GetMonthlyIncome(month, year);
                        break;
                    case (int)ReportMenu.Exit:

                        Console.WriteLine("Exit");
                        return;

                    default:
                        Console.WriteLine("Menyuya uygun eded secin!");

                        break;
                }
            }
            else
            {
                Console.WriteLine("Menyuya uygun eded secin!");
            }

        }
    }

}
