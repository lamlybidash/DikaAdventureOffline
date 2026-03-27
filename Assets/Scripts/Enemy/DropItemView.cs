using System.Collections;
using UnityEngine;

public class DropItemView : MonoBehaviour
{
    public DropResult data;
    private bool isPicked = false; // 🔥 chống nhặt 2 lần
    public bool canPick = false; // Delay để hiển thị

    public void Init(DropResult drop)
    {
        data = drop;
        GetComponent<SpriteRenderer>().sprite = GameDatabase.Instance.itemDatabase.GetItemById(drop.itemDefId).icon;
        gameObject.SetActive(true);
        StartCoroutine(DelayPick());
    }

    public void PickUp()
    {
        if (isPicked || !canPick) return;
        isPicked = true;

        ItemManager.Instance.AddItem(data.itemDefId, data.quantity);

        Destroy(gameObject);
    }

    private IEnumerator DelayPick()
    {
        canPick = false;
        yield return new WaitForSeconds(0.5f);
        canPick = true;
    }
}