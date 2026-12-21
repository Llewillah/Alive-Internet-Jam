using UnityEngine;

public class Customer 
{
    public int id;
    public string name;
    public int totalItems;
    public float totalCost;
    public float totalPay;
    public float totalChange;

    public Customer(int id, string name, int totalItems, int totalCost, int totalPay) 
    {
        this.id = id;
        this.name = name;
        this.totalItems = totalItems;
        this.totalCost = totalCost;
        this.totalPay = totalPay;
        totalChange = totalPay - totalCost;
    }
}
