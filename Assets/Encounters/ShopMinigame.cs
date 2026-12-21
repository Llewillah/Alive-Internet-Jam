using UnityEngine;
using System.Collections.Generic;

public class ShopMinigame : MonoBehaviour
{
    public List<ShopItem> shopItems;
    public CustomerObject customerObj;
    public Customer currentCustomer { get; set; }
    public int itemsScanned;

    private void Start()
    {
        NextCustomer();
    }
    private void Update()
    {
        if (itemsScanned >= currentCustomer.totalItems)
        {
            NextCustomer();
        }
    }

    private void NextCustomer()
    {
        Debug.Log("reset");
        foreach (ShopItem item in shopItems) 
        {
            item.ResetItem();
        }

        itemsScanned = 0;
        currentCustomer = CustomerFactory.GetCustomer(0);
        customerObj.ResetCustomer(currentCustomer.imagePath);
        PlaceObjects();
    }

    private void PlaceObjects()
    {
        for (int i = 0; i < currentCustomer.totalItems; i++) 
        {
            shopItems[i].PlaceItem();
        }
    } 
}
