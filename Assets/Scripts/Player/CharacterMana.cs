using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterMana : MonoBehaviour
{
    public float total_mana;
    public float current_mana;
    public float mana_gen;

    public Character character;
    public Slider manabar;

    private void Awake()
    {
        character = GetComponent<Character>();
    } 

    void Start()
    {
        Setup();
        GenMPF();
    }

    private void Setup()
    {
        total_mana = character.MP;
        current_mana = total_mana;
        mana_gen = character.MPGen;
        manabar.value = current_mana / total_mana;
    }

    public void GenMPF()
    {
        StartCoroutine(IEGenMP());
    }    


    private IEnumerator IEGenMP()
    {
        while (true)
        {
            current_mana = Mathf.Clamp(current_mana + mana_gen, 0, total_mana);
            manabar.value = current_mana / total_mana;
            yield return new WaitForSeconds(1f);
        }
    }

    public bool UseMana(float value) 
    {

        if(value <= current_mana)
        {
            current_mana = Mathf.Clamp(current_mana - value, 0, total_mana);
            manabar.value = current_mana / total_mana;
            return true;
        }
        else
        {
            Debug.Log($"Không đủ mana {value} < {current_mana} ");
            return false;
        }    
    }

}