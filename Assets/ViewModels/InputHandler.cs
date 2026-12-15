
using System;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem;

public static class InputHandler
{
    private static InputAction move;
    private static InputAction interact;
    public static event EventHandler OnInteract;
    public static Vector2 moveDir => move.ReadValue<Vector2>();
    static InputHandler()
    {
        move = InputSystem.actions.FindAction("Move");
        interact = InputSystem.actions.FindAction("Interact");
        interact.performed += ctx => Interact();
    }

    static void Interact() 
    {
        OnInteract?.Invoke(null, EventArgs.Empty);
    }
}
