using UnityEngine;

public class GameDatabase : MonoBehaviour
{
    public static GameDatabase Instance;

    public ItemDatabase itemDatabase;

    private void Awake()
    {
        Instance = this;
        itemDatabase.Init();
    }
}