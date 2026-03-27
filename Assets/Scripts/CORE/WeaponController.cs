using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponController : MonoBehaviour
{

    public static WeaponController instance;
    public event Action<Wand> ChangedWeapon;
    public Wand weapon_current;


    private void Awake()
    {
        if (instance && instance != this)
        {
            Destroy(gameObject);
            return;
        }
     
        instance = this;
    }

    private void Start()
    {
        ChangeWeapon(weapon_current);
    }

    private void ChangeWeapon(Wand wand)
    {
        if (!wand)
        {
            return;
        }
        weapon_current = wand;
        if(ChangedWeapon == null)
        {
        }    
        ChangedWeapon?.Invoke(wand);
    }
    public void Register(Action<Wand> callback)
    {
        ChangedWeapon += callback;

        // Push state hiện tại ngay lập tức
        if (weapon_current != null)
        {
            callback.Invoke(weapon_current);
        }
    }
}