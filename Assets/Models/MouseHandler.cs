using UnityEngine;
using UnityEngine.InputSystem;

public class MouseHandler : MonoBehaviour
{
    InputAction leftClick;

    IDragable curDrag;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftClick = InputSystem.actions.FindAction("Attack");
        leftClick.performed += ctx => DoLeftClick();
        leftClick.canceled += ctx => CancelClick();
    }

    private void Update()
    {
        if (curDrag != null) 
        {
            curDrag.OnDrag(GetMousePos());
        }
    }

    public void DoLeftClick()
    {
        RaycastHit2D hit = Physics2D.Raycast(GetMousePos(), Vector2.zero, 1f);
        IClickable obj = CheckHit(hit);

        if (obj as IDragable != null) 
        { 
            curDrag = obj as IDragable;
        }
        else if (obj != null)
        {
            obj.OnClick();
        }
    }

    public void CancelClick()
    {
        RaycastHit2D hit = Physics2D.Raycast(GetMousePos(), Vector2.zero, 1f);
        IClickable obj = CheckHit(hit);
        
        if (curDrag != null)
        {
            curDrag.OnDragEnd();
            curDrag = null;
        }
    }

    IClickable CheckHit(RaycastHit2D hit)
    {
        if (hit.collider != null)
        {
            return hit.collider.gameObject.GetComponent<MonoBehaviour>() as IClickable;
        }

        return null;
    }

    public Vector2 GetMousePos() 
    {
        return Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    }
}
