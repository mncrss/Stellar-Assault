using UnityEngine;
using UnityEngine.EventSystems;

public class FireButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool IsPressed { get; private set; }

    public void OnPointerDown(PointerEventData e) { IsPressed = true; }
    public void OnPointerUp(PointerEventData e) { IsPressed = false; }
}