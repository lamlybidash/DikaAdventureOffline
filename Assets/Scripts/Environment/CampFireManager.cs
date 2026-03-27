using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CampFireManager : MonoBehaviour
{
    public static CampFireManager instance;
    
    public CampFire camp_fire_active = null;
    private Vector2 respawnPosition = new Vector2(0, 0);

    private void Awake()
    {
        if (instance && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public void SetSave(CampFire cf)
    {
        if (camp_fire_active == null)
        {
            camp_fire_active = cf;
            camp_fire_active.SaveF();
            SaveData();
        }
        else
        {
            if (camp_fire_active != cf)
            {
                camp_fire_active.UnSaveF();
                camp_fire_active = cf;
                camp_fire_active.SaveF();
                SaveData();
            }
        }
    }

    private void SaveData()
    {
        SoundManager.Instance.PlaySFX("check_point");
        respawnPosition = camp_fire_active.transform.position;
        //TODO: Save DATA

    }

    public Vector2 GetCheckpoint()
    {
        return respawnPosition + new Vector2(0, 2);
    }
    public void SetCheckpoint(Vector2 pos)
    {
        respawnPosition = pos;
    }
}