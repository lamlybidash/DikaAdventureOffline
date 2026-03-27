using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Point : MonoBehaviour
{
    public TextMeshProUGUI point_txt;
    public int point;

    public Character character;

    private void Start()
    {
        UpdateUI();
    }


    public void AddPoint(int amount = 1)
    {
        point += amount;
        UpdateUI();
    }

    public void UsePoint()
    {
        point--;
        UpdateUI();
    }

    private void UpdateUI()
    {
        point_txt.text = "Điểm cộng: " + point.ToString();
    }
}