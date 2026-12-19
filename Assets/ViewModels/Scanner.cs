using UnityEngine;

public class Scanner : MonoBehaviour, IClickable, IDragable
{
    public Vector2 scanSize;
    public Transform scanLoc;
    public void OnClick() { }
    public void OnDrag(Vector2 target)
    {
        transform.position = target;

        Collider2D hit = Physics2D.OverlapBox(scanLoc.position, scanSize, 0);

        if (hit) 
        {
            
        }
    }
    public void OnDragEnd() { }
}
