using UnityEngine;

public class Teleporter : MonoBehaviour, IInteractable
{
    public Vector2Int targetLocation;
    public GameSession gS;

    public void Interact() 
    {
        gS.ChangeLocation(targetLocation);
    }
}
