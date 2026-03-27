using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AnimManager : MonoBehaviour
{
    public static AnimManager instance;


    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }


    private void Start()
    {
        
    }

    public void SetTrigger(Animator anim, string trigger)
    {
        anim.SetTrigger(trigger);
    }

    public void SetBool(Animator anim, string parameter, bool status)
    {
        anim.SetBool(parameter, status);
    }

    public string GetCurrentClip(Animator anim)
    {
        return anim.GetCurrentAnimatorClipInfo(0)[0].clip.name;
    }
}