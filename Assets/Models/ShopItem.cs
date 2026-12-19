using UnityEngine;

public class ShopItem : MonoBehaviour, IClickable, IDragable
{
    public bool scanned = false;
    public void OnClick() { }
    public void OnDrag(Vector2 target) 
    {
        transform.position = target;
    }
    public void OnDragEnd() { }
}
