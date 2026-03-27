using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CampFire : MonoBehaviour
{

    public Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Character")
        {
            CampFireManager.instance.SetSave(this);
        }
    }

    public void UnSaveF()
    {
        if (animator.GetBool("Save"))
        {
            animator.SetBool("Save", false);
        }
    }

    public void SaveF()
    {
        if (!animator.GetBool("Save"))
        {
            animator.SetBool("Save", true);
        }
    }
}