using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class CustomerFactory
{
    private static List<Customer> _customers { get; } = new List<Customer>();

    static CustomerFactory() 
    {
        _customers.Add(new Customer(0, "test1", "", 5, 1, 1));
    }

    public static Customer GetCustomer(int id) 
    {
        return _customers.FirstOrDefault(c => c.id == id);
    }
}
