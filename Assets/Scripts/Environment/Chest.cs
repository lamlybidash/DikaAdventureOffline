using UnityEngine;
using System.Collections.Generic;

public class Chest : MonoBehaviour
{
    public string chestID;

    [Header("Drop Data")]
    public MonsterDropTable dropTable;

    [Header("State")]
    public bool isOpened = false;

    [Header("Visual")]
    public Sprite closedSprite;
    public Sprite openedSprite;

    private SpriteRenderer sr;
    private bool canOpen;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        UpdateVisual();
    }

    private void Start()
    {
        canOpen = false;
        if (ChestManager.Instance.IsOpened(chestID))
        {
            isOpened = true;
            UpdateVisual();
        }
    }

    public void OpenChest()
    {
        if (isOpened || !canOpen) return;

        isOpened = true;
        UpdateVisual();
        SoundManager.Instance.PlaySFX("chest_open");
        ChestManager.Instance.MarkOpened(chestID);

        DropLoot();
    }

    private void DropLoot()
    {
        if (dropTable == null) return;

        List<DropResult> results = DropManager.Instance.RollDrop(dropTable);

        foreach (var drop in results)
        {
            for (int i = 0; i < drop.quantity; i++)
            {
                Vector2 offset = new Vector2(
                    Random.Range(-0.5f, 0.5f),
                    Random.Range(0.2f, 0.8f)
                );

                DropManager.Instance.SpawnDrop(drop, (Vector2)transform.position + offset);
            }
        }
    }

    private void UpdateVisual()
    {
        if (sr == null) return;
        sr.sprite = isOpened ? openedSprite : closedSprite;
    }


    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Character")
        {
            canOpen = true;
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Character")
        {
            canOpen = false;
        }
    }
}