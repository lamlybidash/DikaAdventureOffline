using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SkillButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public InputTypeSkill ipType;

    private bool isHolding = false;

    void Update()
    {

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        InputController.instance.OnSkillInput(ipType);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
        InputController.instance.OnExitSkillInput(ipType);
    }
}