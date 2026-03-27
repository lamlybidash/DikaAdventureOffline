using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MoveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public InputTypeMove ipType;

    private bool isHolding = false;

    void Update()
    {

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        InputController.instance.OnMoveInput(ipType);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
        InputController.instance.OnExitMoveInput(ipType);
    }
}