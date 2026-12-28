using CarRental.Business.Interfaces;
using CarRental.Core.Entities;
using CarRental.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Services
{
    public class CustomerService : ICustomerService
    {
        public List<Customer> GetCustomers()
        {
            return CarRentalContext.Customers;
        }
    }
}
