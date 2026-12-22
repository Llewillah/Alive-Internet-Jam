using UnityEngine;
using System.Collections.Generic;
using System;

public class ShopMinigame : MonoBehaviour
{
    public List<ShopItem> shopItems;
    public CustomerObject customerObj;
    public Customer currentCustomer { get; set; }
    public int itemsScanned;
    public float currentTotal = 0;

    private void Start()
    {
        StartMinigame();
    }
    private void Update()
    {
        if (itemsScanned >= currentCustomer.totalItems)
        {
            EndCustomer();   
        }
    }

    public void StartMinigame() 
    {
        customerObj.OnCustomerArrive += PlaceObjects;
        customerObj.OnCustomerLeave += NextCustomer;

        NextCustomer(this, EventArgs.Empty);
    }

    public void EndMiniGame() 
    {
        customerObj.OnCustomerArrive -= PlaceObjects;
        customerObj.OnCustomerLeave -= NextCustomer;
    }

    public void ScanItem() 
    {
        itemsScanned++;
    }

    private void EndCustomer() 
    {
        foreach (ShopItem item in shopItems)
        {
            item.ResetItem();
        }

        foreach (string s in currentCustomer.GetDialogue(1))
        {
            DialogueManager.instance.AddDialogue(s);
        }

        itemsScanned = 0;
        currentTotal = 0;

        customerObj.EndCustomer();
    }

    private void NextCustomer(object sender, EventArgs e)
    {
        currentCustomer = CustomerFactory.GetCustomer(0);
        customerObj.ResetCustomer(currentCustomer.id);
    }

    private void PlaceObjects(object sender, EventArgs e)
    {
        foreach (string s in currentCustomer.GetDialogue(0))
        {
            DialogueManager.instance.AddDialogue(s);
        }

        for (int i = 0; i < currentCustomer.totalItems; i++) 
        {
            shopItems[i].PlaceItem();
        }
    } 
}
