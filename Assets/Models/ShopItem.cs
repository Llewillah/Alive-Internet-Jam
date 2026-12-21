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

    public void ResetItem() 
    {
        gameObject.SetActive(false);
        scanned = false;
    }

    public void PlaceItem() 
    {
        gameObject.SetActive(true);
    }
}
