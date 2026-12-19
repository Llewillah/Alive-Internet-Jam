using UnityEngine;
using System.Collections.Generic;

public class ShopMinigame : MonoBehaviour
{
    public List<ShopItem> shopItems;
    public CustomerObject customerObj;
    public Customer currentCustomer { get; set; }
    public int itemsScanned;
    private void Update()
    {
        if (itemsScanned >= currentCustomer.totalItems) 
        {
            NextCustomer();
        }
    }

    private void NextCustomer() 
    {
        itemsScanned = 0;
        customerObj.ResetCustomer(currentCustomer.imagePath);
    }
}
