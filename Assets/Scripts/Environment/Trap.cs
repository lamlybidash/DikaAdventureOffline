using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Trap : MonoBehaviour
{
    public bool is1Shot;
    public float damage;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Character")
        {
            if(is1Shot)
            {
               collision.GetComponent<CharacterHealth>().OneShotKill();
            }
            else
            {
                collision.GetComponent<CharacterHealth>().TakeDamage(damage);
            }
        }
    }
}