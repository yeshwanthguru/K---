using UnityEngine;
using UnityEngine.EventSystems;

// Reports press and release. Unity needs this file name to match the class name.
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public bool IsHeld { get; private set; }
    public System.Action Pressed;
    public System.Action Released;

    public void OnPointerDown(PointerEventData e)
    {
        IsHeld = true;
        Pressed?.Invoke();
    }

    public void OnPointerUp(PointerEventData e)
    {
        if (!IsHeld) return;
        IsHeld = false;
        Released?.Invoke();
    }

    public void OnPointerExit(PointerEventData e)
    {
        OnPointerUp(e);
    }
}
