using CarRental.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Interfaces
{
    public interface ICustomerService
    {
        List<Customer> GetCustomers();
    }
}