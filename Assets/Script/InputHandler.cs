using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler
{
    public static bool IsTouchDetected()
    {
        #if UNITY_EDITOR
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                {
                    Debug.Log("clicandooo");
                    return true;
                }
        #endif
                if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
                {
                    Debug.Log("Tocando na tela!");
                    return true;
                }
                return false;
    }

    public static bool IsHolding()
    {
        #if UNITY_EDITOR
                if (Mouse.current != null && Mouse.current.leftButton.isPressed)
                {
                    return true;
                }
        #endif
                if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                {
                    return true;
                }
                return false;
    }

    public static bool WasReleased()
    {
        #if UNITY_EDITOR
                if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame)
                {
                    Debug.Log("Soltou o mouse!");
                    return true;
                }
        #endif
                if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
                {
                    Debug.Log("Soltou o toque!");
                    return true;
                }
                return false;
    }

    public static bool TryRayCastHit(out RaycastHit hitObject)
    {
        #if UNITY_EDITOR
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                {
                    Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
                    if (Physics.Raycast(ray, out hitObject))
                    {
                        Debug.Log("Raycast hit (Editor): " + hitObject.transform.name);
                        return true;
                    }
                }
        #endif
                if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
                {
                    var position = Touchscreen.current.primaryTouch.position.ReadValue();
                    Ray ray = Camera.main.ScreenPointToRay(position);
                    if (Physics.Raycast(ray, out hitObject))
                    {
                        Debug.Log("Raycast hit (Device): " + hitObject.transform.name);
                        return true;
                    }
                }
                hitObject = default;
                return false;
    }
}