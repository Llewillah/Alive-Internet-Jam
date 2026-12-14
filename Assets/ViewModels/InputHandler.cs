using UnityEngine;
using UnityEngine.InputSystem;

public static class InputHandler
{
    private static InputAction move;
    public static Vector2 moveDir => move.ReadValue<Vector2>();
    static InputHandler()
    {
        move = InputSystem.actions.FindAction("Move");
    }
}
