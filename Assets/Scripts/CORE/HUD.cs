using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    private PlayerData player_data;

    public TextMeshProUGUI displayName;
    public Image avatar;

    private void Start()
    {
    }

    public void UpdateInfor(PlayerData p_data)
    {
        player_data = p_data;
        avatar.sprite = Resources.Load<Sprite>("Avatars/" + player_data.avatarName);
        displayName.text = player_data.displayName;
    }
}