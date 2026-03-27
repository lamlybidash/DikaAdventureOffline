using System.Collections.Generic;
using UnityEngine;

public class ChestManager : MonoBehaviour
{
    public static ChestManager Instance;

    private HashSet<string> openedChests = new HashSet<string>();

    void Awake()
    {
        Instance = this;
    }

    public void MarkOpened(string chestID)
    {
        openedChests.Add(chestID);
    }

    public bool IsOpened(string chestID)
    {
        return openedChests.Contains(chestID);
    }

    public List<string> GetOpenedChests()
    {
        return new List<string>(openedChests);
    }

    public void LoadOpenedChests(List<string> list)
    {
        openedChests = new HashSet<string>(list);
    }
}