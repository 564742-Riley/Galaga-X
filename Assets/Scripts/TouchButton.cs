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
        if (isLeft)
        {
            player.MoveLeft();
        }
        else
        {
            player.MoveRight();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        player.StopMoving();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        player.StopMoving();
    }
}