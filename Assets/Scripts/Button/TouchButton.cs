using UnityEngine;
using UnityEngine.EventSystems;

public class TouchButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    public PlayerController player;
    public bool isLeft;

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("BUTTON PRESSED: " + gameObject.name);

        if (player == null)
        {
            Debug.LogError("PLAYER IS NOT ASSIGNED!");
            return;
        }

        Debug.Log("PLAYER FOUND!");

        if (isLeft)
            player.MoveLeft();
        else
            player.MoveRight();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("BUTTON RELEASED");

        if (player != null)
            player.StopMoving();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("BUTTON EXIT");

        if (player != null)
            player.StopMoving();
    }
    public void TestButton()
    {
        Debug.Log("NORMAL UI BUTTON WORKS!");
    }
}