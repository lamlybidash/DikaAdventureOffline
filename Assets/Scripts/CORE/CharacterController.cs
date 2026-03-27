using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public static CharacterController instance;
    public Character CurrentCharacter;

    public event Action<Character> ChangedCharacter;


    private void Awake()
    {
        if (instance && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    void Start()
    {
        ChangedChracter(CurrentCharacter);
    }

    void Update()
    {
        
    }

    public Transform GetTransformCharacter()
    {
        return CurrentCharacter.transform;
    }
    public void ChangedChracter(Character character)
    {
        CurrentCharacter = character;
        ChangedCharacter?.Invoke(character);
    }
    public void Register(Action<Character> callback)
    {
        ChangedCharacter += callback;

        // Push state hiện tại ngay lập tức
        if (CurrentCharacter != null)
        {
            callback.Invoke(CurrentCharacter);
        }
    }
}