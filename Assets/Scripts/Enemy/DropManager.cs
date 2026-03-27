using System.Collections.Generic;
using UnityEngine;

public class DropManager : MonoBehaviour
{
    public static DropManager Instance;

    public GameObject dropPrefab;

    void Awake()
    {
        Instance = this;
    }

    public List<DropResult> RollDrop(MonsterDropTable table)
    {
        List<DropResult> results = new List<DropResult>();

        foreach (var drop in table.drops)
        {
            float roll = Random.value;

            if (roll <= drop.dropRate)
            {
                int quantity = Random.Range(drop.minQuantity, drop.maxQuantity + 1);

                results.Add(new DropResult
                {
                    itemDefId = drop.itemDefId,
                    quantity = quantity
                });
            }
        }

        return results;
    }


    public void SpawnDrop(DropResult drop)
    {
        GameObject obj = Instantiate(dropPrefab, transform.position, Quaternion.identity);

        obj.GetComponent<DropItemView>().Init(drop);
    }

    public void SpawnDrop(DropResult drop, Vector2 position)
    {
        GameObject obj = Instantiate(dropPrefab, position, Quaternion.identity);
        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        Vector2 force = new Vector2(Random.Range(-1f, 1f), Random.Range(2f, 4f));
        rb.AddForce(force, ForceMode2D.Impulse);

        obj.GetComponent<DropItemView>().Init(drop);
    }
}