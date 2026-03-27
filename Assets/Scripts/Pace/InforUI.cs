using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InforUI : MonoBehaviour
{
    public Character character;
    public Point point_ctl;

    public TextMeshProUGUI hp_txt;
    public TextMeshProUGUI mp_txt;
    public TextMeshProUGUI ap_txt;
    public TextMeshProUGUI mpgen_txt;
    public TextMeshProUGUI def_txt;

    public Button hp_btn;
    public Button mp_btn;
    public Button ap_btn;
    public Button mpgen_btn;
    public Button def_btn;

    private void Awake()
    {
        point_ctl.GetComponent<Point>();
    }

    private void Start()
    {
        UpdateUI();
        SetupBtn();
    }


    public void UsePoint(string paragram)
    {
        if (point_ctl.point <= 0)
        {
            return;
        }    

        switch(paragram)
        {
            case ("hp"):
                {
                    character.points.HP++;
                    break;
                }

            case ("mp"):
                {
                    character.points.MP++;
                    break;
                }

            case ("ap"):
                {
                    character.points.AP++;
                    break;
                }

            case ("mpgen"):
                {
                    character.points.MPGen++;
                    break;
                }

            case ("def"):
                {
                    character.points.Def++;
                    break;
                }

            default:
                {
                    break;
                }

        }
        point_ctl.UsePoint();
        UpdateUI();
    }

    public void UpdateUI()
    {
        hp_txt.text = character.HP.ToString();
        mp_txt.text = character.MP.ToString();
        ap_txt.text = character.AP.ToString();
        mpgen_txt.text = character.MPGen.ToString();
        def_txt.text = character.Def.ToString();
    } 

    private void SetupBtn()
    {
        hp_btn.onClick.AddListener(() => { UsePoint("hp"); });
        mp_btn.onClick.AddListener(() => { UsePoint("mp"); });
        ap_btn.onClick.AddListener(() => { UsePoint("ap"); });
        mpgen_btn.onClick.AddListener(() => { UsePoint("mpgen"); });
        def_btn.onClick.AddListener(() => { UsePoint("def"); });
    }    
}