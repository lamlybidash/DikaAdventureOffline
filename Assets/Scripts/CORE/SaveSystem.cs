using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string path = Application.persistentDataPath + "/save.json";

    public static void SaveGame()
    {
        SaveData data = new SaveData();

        // Inventory
        data.inventory = Inventory.Instance.items;

        // Player
        Vector2 pos = CharacterController.instance.CurrentCharacter.transform.position;
        data.playerPosX = pos.x;
        data.playerPosY = pos.y;

        // Checkpoint
        Vector2 cp = CampFireManager.instance.GetCheckpoint();
        data.checkpointX = cp.x;
        data.checkpointY = cp.y;

        // Chest
        data.openedChests = ChestManager.Instance.GetOpenedChests();

        data.stats = CharacterController.instance.CurrentCharacter.points;
        CharacterExp c_exp = CharacterController.instance.CurrentCharacter.GetComponent<CharacterExp>();
        data.level = c_exp.level;
        data.exp_c = c_exp.expCurrent;
        data.exp_n = c_exp.expNext;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);

        Debug.Log("Saved to: " + path);
    }

    public static void LoadGame()
    {
        if (!File.Exists(path)) return;

        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        // Inventory
        Inventory.Instance.items = data.inventory;

        // Player
        CharacterController.instance.CurrentCharacter.transform.position =
            new Vector2(data.playerPosX, data.playerPosY);

        // Checkpoint
        CampFireManager.instance.SetCheckpoint(
            new Vector2(data.checkpointX, data.checkpointY)
        );

        // Chest
        ChestManager.Instance.LoadOpenedChests(data.openedChests);

        CharacterExp c_exp = CharacterController.instance.CurrentCharacter.GetComponent<CharacterExp>();
        c_exp.LoadData(data.level, data.exp_c, data.exp_n);
    }
}