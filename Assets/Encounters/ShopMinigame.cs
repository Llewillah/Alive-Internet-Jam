using UnityEngine;

public class ShopMinigame : MonoBehaviour
{
    public Customer currentCustomer { get; set; }
    public int itemsScanned, totalItems;

    private void Update()
    {
        if (itemsScanned > totalItems) 
        {
            NextCustomer();
        }
    }

    private void NextCustomer() 
    {
        itemsScanned = 0;
    }
}
