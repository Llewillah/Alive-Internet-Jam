using System.Collections.Generic;
using System.Linq;

public class Customer 
{
    public int id;
    public string name;
    public int totalItems;
    public float totalCost;
    public float totalPay;
    public float totalChange;
    public List<DialogueHolder> dialogue = new List<DialogueHolder>();

    public Customer(int id, string name, int totalItems, int totalCost, int totalPay) 
    {
        this.id = id;
        this.name = name;
        this.totalItems = totalItems;
        this.totalCost = totalCost;
        this.totalPay = totalPay;
        totalChange = totalPay - totalCost;
    }

    public List<string> GetDialogue(int id) 
    {
        return dialogue.FirstOrDefault(d => d.id == id).dialogue;
    }
}
