using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TypeBullet
{
    Character,
    Enemy
}


public class Bullet : MonoBehaviour
{
    public float speed;
    public int direct;
    private bool isDestroy;
    public TypeBullet typeBullet;
    public event Action<GameObject> OnCollisionEnter;


    private void Start()
    {
        isDestroy = false;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Enemy" && typeBullet == TypeBullet.Character)
        {
            OnCollisionEnter?.Invoke(collision.gameObject);
            DestroyF();
        }
        if (collision.tag == "Character" && typeBullet == TypeBullet.Enemy)
        {
            OnCollisionEnter?.Invoke(collision.gameObject);
            DestroyF();
        }
        if (collision.tag == "Wall")
        {
            DestroyF();
        }

    }

    public void MoveF(float speed, int direct)
    {
        this.speed = speed;
        this.direct = direct;
        transform.rotation = Quaternion.Euler(0, (1 - direct) * 90, 0);
        StartCoroutine(IEMove());
    }
    
    private IEnumerator IEMove()
    {
        StartCoroutine(IEDestroy());
        while (!isDestroy) 
        {
            transform.position += new Vector3(direct * speed * Time.deltaTime, 0, 0);
            yield return null;
        }
        DestroyF();
    }
    private IEnumerator IEDestroy()
    {
        yield return new WaitForSeconds(3);
        isDestroy = true;
    }

    private void DestroyF()
    {
        StopAllCoroutines();
        Destroy(gameObject);
    }

    public void ClearEvent()
    {
        OnCollisionEnter = null;
    }
}