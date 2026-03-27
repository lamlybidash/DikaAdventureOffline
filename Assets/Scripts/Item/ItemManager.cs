using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance;

    private List<ItemDefinitionData> _itemList = new List<ItemDefinitionData>();
    private Dictionary<int, ItemDefinitionData> _itemDefDict = new Dictionary<int, ItemDefinitionData>();
    private Dictionary<int, Sprite> _spriteDefDict = new Dictionary<int, Sprite>();
    private Dictionary<int, ItemInstance> _itemInsDict = new Dictionary<int, ItemInstance>();

    private List<ItemInstance> _inventory;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
    }

    private void LoadItem()
    {

    } 

    // BUILD DICTIONARY
    void BuildDictionaryTemplate()
    {
        _itemDefDict.Clear();

        foreach (var item in _itemList)
        {
            _itemDefDict[item.id] = item;
            _spriteDefDict[item.id] = Resources.Load<Sprite>($"Items/tile{item.id}");
            Debug.Log(_spriteDefDict[item.id]);

        }
    }

    // GET ALL
    public List<ItemDefinitionData> GetAll()
    {
        return _itemList;
    }
    
    // GET BY ID
    public ItemDefinitionData GetById(int id)
    {
        if (_itemDefDict.TryGetValue(id, out var item))
            return item;

        Debug.LogWarning("ItemDefinitionData not found: " + id);
        return null;
    }



    //--------------------------------- Item instance -----------------



    //Thêm vật phẩm cho nhân vật, chủ yếu từ hàm drop
    public void AddItem(int defId, int quantity, Action onSuccess = null)
    {

        AddItemRequest data = new AddItemRequest
        {
            defId = defId,
            quantity = quantity
        };
    }




    void BuildDictionaryInstance()
    {
        _itemInsDict.Clear();

        foreach (var item in _inventory)
        {
            _itemInsDict[item.Id] = item;
        }
    }

    public Sprite GetImage(int idDef)
    {
        _spriteDefDict.TryGetValue(idDef, out Sprite image);
        return image;
    }

}