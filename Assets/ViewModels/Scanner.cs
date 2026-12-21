using UnityEngine;

public class Scanner : MonoBehaviour, IClickable, IDragable
{
    public ShopMinigame sMG;
    public LayerMask itemsLayer;
    public Vector2 scanSize;
    public Transform scanLoc;
    public void OnClick() { }
    public void OnDrag(Vector2 target)
    {
        transform.position = target;

        Collider2D hit = Physics2D.OverlapBox(scanLoc.position, scanSize, 0, itemsLayer);

        if (hit) 
        {
            if (hit.gameObject.TryGetComponent<ShopItem>(out ShopItem item))
            {
                if (!item.scanned)
                {
                    Debug.Log("Item Scanned");
                    item.scanned = true;
                    sMG.itemsScanned++;
                }
            }
        }
    }
    public void OnDragEnd() { }
}
