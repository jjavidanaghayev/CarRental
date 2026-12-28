using CarRental.Business.Interfaces;
using CarRental.Business.Services;
using CarRental.Core.Entities;
using CarRental.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.ConsoleApp.Controllers
{
    public class CustomerController
    {
        readonly ICustomerService _customerService;

        public CustomerController() => _customerService = new CustomerService();

        public void GetAll()
        {
            var customers = _customerService.GetCustomers();

            foreach (var customer in customers)
            {
                Console.WriteLine($"Id: {customer.Id} Name: {customer.Fullname}");
            }
        }
        public void NewCustomerAdd(string fullname,DateTime birthDate,long number)
        {
         
        {
                Customer customer = new()
                {
                    Fullname = fullname,
                    BirthDay = birthDate,
                    Number = number
                };

            CarRentalContext.Customers.Add(customer);
        }
    }
    }

   
}
