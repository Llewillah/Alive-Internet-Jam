using UnityEngine;
using System.Collections.Generic;
public class DialogueHolder
{
    public int id;
    public List<string> dialogue = new List<string>();

    public DialogueHolder(int id) { this.id = id; }
}
