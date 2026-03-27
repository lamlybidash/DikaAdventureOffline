using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundDatabase", menuName = "Game/Sound Database")]
public class SoundDatabase : ScriptableObject
{
    public List<SoundData> sounds;

    private Dictionary<string, SoundData> dict;

    public void Init()
    {
        dict = new Dictionary<string, SoundData>();

        foreach (var s in sounds)
        {
            dict[s.id] = s;
        }
    }

    public SoundData Get(string id)
    {
        if (dict == null) Init();
        return dict.ContainsKey(id) ? dict[id] : null;
    }
}