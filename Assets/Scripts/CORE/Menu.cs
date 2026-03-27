using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject LoginPN;
    public GameObject SettingPN;
    public GameObject LoginBtn;
    public TextMeshProUGUI welcome_txt;

    public void OnStartButtonClick()
    {
        SceneManager.LoadScene("SampleScene");
    }
  
    public void OnLoginPanelButtonClick()
    {
        LoginPN.SetActive(true);
    }

    public void CloseLoginPanel()
    {
        LoginPN.SetActive(false);
    }

    public void OnSettingPanelButtonClick()
    {
        SettingPN.SetActive(true);
    }

    public void CloseSettingPanel()
    {
        SettingPN.SetActive(false);
    }

    public void LoginSuccess(string username)
    {
        welcome_txt.text = "welcome " + username;
        LoginBtn.SetActive(false);
        CloseLoginPanel();
    }
}