using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if(collision.tag == "Item")
    //    {  
    //        Debug.Log("Nhặt" + collision.name);
    //        var drop = collision.GetComponent<DropItemView>();

    //        if (drop != null)
    //        {
    //            drop.PickUp();
    //        }
    //    }
    //}

    public void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Item")
        {
            Debug.Log("Nhặt" + collision.name);
            var drop = collision.GetComponent<DropItemView>();

            if (drop != null)
            {
                drop.PickUp();
            }
        }
    }
}