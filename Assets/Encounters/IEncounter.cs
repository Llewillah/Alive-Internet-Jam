using System;
using UnityEngine;

public interface IEncounter 
{
    public event EventHandler onEncounterEnd;
    public void StartEncounter();
}
