using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonToolController : MonoBehaviour
{
    public GameObject friendPanel;
    public GameObject tradePanel;
    public GameObject bagPanel;
    public GameObject inforPanel;
    public GameObject upgradePanel;
    public GameObject craftPanel;

    public GameObject bigInforPanel;



    public void OpenFriendPN()
    {
        friendPanel.SetActive(true);
    }
    public void CloseFriendPN()
    {
        friendPanel.SetActive(false);
    }
    public void OpenTradePN()
    {
        tradePanel.SetActive(true);
    }
    public void CloseTradePN()
    {
        tradePanel.SetActive(false);
    }
    public void OpenBagPN()
    {
        bagPanel.SetActive(true);
    }
    public void CloseBagPN()
    {
        bagPanel.SetActive(false);
    }
    public void OpenInforPN()
    {
        inforPanel.SetActive(true);
    }
    public void CloseInforPN()
    {
        inforPanel.SetActive(false);
    }
    public void OpenUpgradePN()
    {
        upgradePanel.SetActive(true);
    }
    public void CloseUpgradePN()
    {
        upgradePanel.SetActive(false);
    }
    public void OpenCraftPN()
    {
        craftPanel.SetActive(true);
    }
    public void CloseCraftPN()
    {
        craftPanel.SetActive(false);
    }
    public void OpenBigInforPanel()
    {
        bigInforPanel.SetActive(true);
    }
    public void CloseBigInforPanel()
    {
        bigInforPanel.SetActive(false);
    }
}