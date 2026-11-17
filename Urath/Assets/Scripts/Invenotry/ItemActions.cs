using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemActions : MonoBehaviour
{
    [SerializeField] GameObject myActions;
    [SerializeField] Transform inventoriesPanel;
    [SerializeField] Button inventoryButton;
    int myInventory;

    private bool actionsUp;
    inventoryController inventoryHandler;
    [SerializeField] TabController tabManager;
    Item itemPrefab;
    BattleManager battleHandler;
    [SerializeField] Image equippedItem;
    [SerializeField] GameObject newAb;

    void Start()
    {
        foreach(Transform child in inventoriesPanel)
        {
            Destroy(child.gameObject);
        }

        myActions.SetActive(false);
        inventoryHandler = FindAnyObjectByType<inventoryController>();
        battleHandler = FindAnyObjectByType<BattleManager>();
        tabManager = Object.FindAnyObjectByType<TabController>();
        itemPrefab = GetComponent<Item>();
        inventoriesPanel.gameObject.SetActive(false);
        if(equippedItem != null){
            equippedItem.enabled = false;
        }

        Transform myInv = transform.parent?.parent;
        myInventory = myInv.GetSiblingIndex();

        Transform inventoryParent = myInv.parent;
        //print("Name of my inventory is " + myInv.gameObject.name);
        //print("Inv par " + inventoryParent.gameObject.name);
        int numberOfInvs = inventoryParent.childCount;

        for(int i = 0; i < numberOfInvs; i++){
            Button btn = Instantiate(inventoryButton, inventoriesPanel);
            //Make every inventory button

            Transform obj = inventoryParent.GetChild(i);
            TextMeshProUGUI buttonText = btn.GetComponentInChildren<TextMeshProUGUI>();
            buttonText.text = obj.gameObject.name;
            //update btn text to match the inventories name

            //btn.onClick.AddListener(() => GiveTo(i));
        }
    }

    public void ShowActions()
    {
        Transform myBtn = inventoriesPanel.GetChild(myInventory);
        Destroy(myBtn.gameObject);

        if(actionsUp)
        {
            myActions.SetActive(false);
            actionsUp = false;
        }
        else{
            myActions.SetActive(true);
            actionsUp = true;
        }
    }

    public void OnGive()
    {
        inventoriesPanel.gameObject.SetActive(true);
            //instantiate buttons based on the number of siblings in a parent object 
    }

    public void GiveTo(string btnName)
    {
        //get an int based on who clicked (could use sibling index +1)
        //Debug.Log(position.ToString());

        //With string go through tabNames
        //get index of 
        bool itemAdded = inventoryHandler.TransferItem(this.gameObject, btnName);
                
            if(itemAdded)
            {
                //Item obj = itemPrefab.GetComponent<Item>();
                //obj.PickUp();
                //above is to show item pickup announcement instead add display text that item was transfered to someone else

                Destroy(this.gameObject);
            }
        inventoriesPanel.gameObject.SetActive(false);
    }

    public void OnDrop()
    {
        Destroy(this.gameObject);
    }

    public void OnUse()
    {
        int who = tabManager.GetPage();
        //if item is an armor 
        if (itemPrefab.isArmor)
        {
            //Detect which tab is active using tab controller 
            int defense = itemPrefab.DefenseBuff;
            equippedItem.enabled = true;
            //set an int to who tab controller gets and send it to equip armor
            battleHandler.EquipArmor(defense, who);
        }
        //if item is a food
        if (itemPrefab.isFood)
        {
            //Get int from tab for which is active 
            //send into to battle handler
            int health = itemPrefab.HpGain;
            battleHandler.Heal(health, who);
            Destroy(this.gameObject);
            
        }
        //if item is an ability 
        if (itemPrefab.isAbility)
        {
            //battle handler add ability
            //int from tab manager 
            battleHandler.AddAbility(newAb, who, this.gameObject);
        }
        else 
        {
            Debug.Log("Item doesnt have a type selected");
            return;
        }
    }
}
