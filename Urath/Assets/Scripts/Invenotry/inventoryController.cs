using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class inventoryController : MonoBehaviour
{
   // [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject slotPrefab;
    private MenuController menuHandler;
    [SerializeField] int slotCount;
    //public GameObject[] itemPrefabs;
    [SerializeField] private List<GameObject> characterInventorys = new List<GameObject>();
    [SerializeField] private Transform inventoryParent;
    [SerializeField] private GameObject inventoryPrefab;
    [SerializeField] private TabController tabManager;

    private ItemDictionary itemDictionary;

    void Start()
    {
        itemDictionary = FindAnyObjectByType<ItemDictionary>();
        tabManager = FindAnyObjectByType<TabController>();
        menuHandler = FindAnyObjectByType<MenuController>();

       // for(int i = 0; i < slotCount; i++)
      //  {
           // inventorySlot slot = Instantiate(slotPrefab, inventoryPanel.transform).GetComponent<inventorySlot>();
           // if(i < itemPrefabs.Length)
          ////  {
          //      GameObject item = Instantiate(itemPrefabs[i], slot.transform);
         //       item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        //        slot.currentItem = item;
        //    }
        // }
    }

    public bool TransferItem(GameObject item, string objName)
    {
        //change inventory to string 
        foreach (GameObject obj in characterInventorys){
            if(obj != null && obj.name == objName){
                GameObject selectedInv = obj;
                    foreach(Transform slotTransform in selectedInv.transform) //auto adds to Migi inventory
                {
                    inventorySlot slot = slotTransform.GetComponent<inventorySlot>();
                    if (slot != null && slot.currentItem == null)
                    {
                        GameObject newItem = Instantiate(item, slotTransform);
                        newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                        slot.currentItem = newItem;
                        return true;
                    }
                }
            }
        }

        Debug.Log("Inventory is full");
        return false; 
    }

    public bool AddItem(GameObject itemPrefab)
    {
        //Look for an emptyslot
        foreach(Transform slotTransform in characterInventorys[0].transform) //auto adds to Migi inventory
        {
            inventorySlot slot = slotTransform.GetComponent<inventorySlot>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject newItem = Instantiate(itemPrefab, slotTransform);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = newItem;
                return true;
            }
        }
        Debug.Log("Inventory is full");
        return false;
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>();
        {
            //need to go through each inventory
            for (int i = 0; i < characterInventorys.Count; i++)
            {
                if (characterInventorys[i] != null){
                    foreach(Transform slotTransform in characterInventorys[i].transform)
                    {
                        inventorySlot slot = slotTransform.GetComponent<inventorySlot>();
                        if(slot.currentItem != null)
                        {
                            Item item = slot.currentItem.GetComponent<Item>();
                            invData.Add(new InventorySaveData { itemID = item.ID, slotIndex = slotTransform.GetSiblingIndex(), whichInv = i});
                        }
                    }
                }
            }
            return invData;
        }
    }

    public bool MakeInventories(int howMany, List<CharacterSaveData> character)
    {
        //print(howMany.ToString());
        int i; 
        for (i = 0; i < howMany; i++)
            {
                //print(i.ToString() + " " + character[i].who);
                //Attach to character invenotries parent obj
                GameObject inv = Instantiate(inventoryPrefab, inventoryParent);
                characterInventorys.Add(inv);
                tabManager.pages.Add(inv); //add the game object to the tab manager
                inv.name = character[i].who;
                //print("added it to both tab manager and character inventories list");
            }
        if (i == howMany){
                    tabManager.updateTabs();
                    //print("Returned True");
                    return true;
                    //tabManager.updateTabNames();
                }
        else{
            print("Return False");
            return false;
        }
    }

    public void SetInventoryItems(List<InventorySaveData> invData)
    {
        //print("Set Items Called");
        //Clear out inventory
        foreach(GameObject obj in characterInventorys)
        {
            foreach(Transform child in obj.transform)
            {
                Destroy(child.gameObject);
            }
        }

        //Create new slots
        foreach(GameObject obj in characterInventorys)
        {
            MigiInvManager inv = obj.GetComponent<MigiInvManager>();
            inv.CreateSlots(slotPrefab, slotCount);
            //print("Instantiated Slots");
        }

        foreach(InventorySaveData data in invData)
        {
            CheckInv(data);
        }
    }

    void CheckInv(InventorySaveData data)
    {
        GameObject inv = characterInventorys[data.whichInv];
        inventorySlot slot = inv.transform.GetChild(data.slotIndex).GetComponent<inventorySlot>();
            GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);
            if(itemPrefab != null)
            {
                GameObject item = Instantiate(itemPrefab, slot.transform);
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = item;
            }
        //menuHandler.DisableOnStart();
    }

    public void AddInventory()
    {
        tabManager.updateTabs();
    }
}
