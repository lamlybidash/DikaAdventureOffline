using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterExp : MonoBehaviour
{
    public int level;
    [SerializeField] private TextMeshProUGUI _levelText;
    public float expNext;
    public float expCurrent;

    public void GainExp(float expAmount)
    {
        expCurrent += expAmount;
        _levelText.text = $"{level}\n({(expCurrent  / expNext) * 100}%)";

        if (expCurrent >= expNext)
        {
            float remainder = expCurrent - expNext;
            level++;
            _levelText.text = $"{level}\n({(expCurrent  / expNext) * 100}%)";
            expCurrent = 0;
            expNext += CheckExpNextBonus();

            GainExp(remainder);
        }
    }


    private float CheckExpNextBonus()
    {
        if (level == 1)
        {
            return 5;
        }
        if (level <= 20)
        {
            return 10;
        }
        if (level <= 40)
        {
            return 12;
        }
        return 14;
    }
    public void ResetLevelChar()
    {
        level = 1;
        expCurrent = 0;
        expNext = 5;
    }

    public void LoadData(int level, float exp_current, float exp_next)
    {
        this.level = level;
        expCurrent = exp_current;
        expNext = exp_next;
    }
}