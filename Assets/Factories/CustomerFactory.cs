using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class CustomerFactory
{
    private static List<Customer> _customers { get; } = new List<Customer>();

    static CustomerFactory() { }

    public static Customer GetCustomer(int id) 
    {
        return _customers.FirstOrDefault(c => c.id == id);
    }
}
