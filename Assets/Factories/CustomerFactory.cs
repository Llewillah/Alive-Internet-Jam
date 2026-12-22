using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class CustomerFactory
{
    private static List<Customer> _customers { get; } = new List<Customer>();

    static CustomerFactory() 
    {
        Customer test1 = new Customer(0, "test1", 5, 1, 1);
        
        DialogueHolder startDialogue = new DialogueHolder(0);
        startDialogue.dialogue.Add("Hello, I am Test1! You probably shouldnt be seeing this, but here I am!");
        startDialogue.dialogue.Add("Make sure that everything is working!");
        test1.dialogue.Add(startDialogue);

        DialogueHolder leaveDialogue = new DialogueHolder(1);
        leaveDialogue.dialogue.Add("I guess ill be leaving now, looks like everything worked!");
        test1.dialogue.Add(leaveDialogue);

        _customers.Add(test1);
    }

    public static Customer GetCustomer(int id) 
    {
        return _customers.FirstOrDefault(c => c.id == id);
    }
}
