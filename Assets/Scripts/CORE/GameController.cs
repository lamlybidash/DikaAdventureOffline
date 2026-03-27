using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController instance;

    public GameObject LosePN;
    public GameObject WinPN;

    private void Awake()
    {
        if (instance && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public void WinGame()
    {
        WinPN.SetActive(true);
        Time.timeScale = 0;
    }

    public void DieF()
    {
        LosePN.SetActive(true);
        Time.timeScale = 0;
    }

    public void Respawn()
    {
        Character character = CharacterController.instance.CurrentCharacter;
        character.transform.position = CampFireManager.instance.GetCheckpoint();
        character.GetComponent<CharacterHealth>().Revive();
        character.GetComponent<PlayerMovement>().Idle();
        LosePN.SetActive(false);
        Time.timeScale = 1;
    }

    public void Revive()
    {
        Character character = CharacterController.instance.CurrentCharacter;
        character.GetComponent<CharacterHealth>().Revive();
        character.GetComponent<PlayerMovement>().Idle();
        LosePN.SetActive(false);
        Time.timeScale = 1;
    }
}