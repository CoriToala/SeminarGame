using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using Cinemachine;
using System.Linq;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private inventoryController inventoryController;
    private AbilityController abilityController;
    [SerializeField]private CharacterElementController characterController;
    SnakeManager spawnController;

    private Chest[] chests;
    private CharacterUnit[] units;

    void Start()
    {
        //define save location
        
        InitializeComponents();
        LoadGame();
    }

    private void GetUnits()
    {
        units = Object.FindObjectsByType<CharacterUnit>(FindObjectsSortMode.None);
    }

    private void  InitializeComponents()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = GetComponent<inventoryController>();
        abilityController = GetComponent<AbilityController>();
        characterController = GetComponent<CharacterElementController>();
        spawnController = FindAnyObjectByType<SnakeManager>();

        chests = Object.FindObjectsByType<Chest>(FindObjectsSortMode.None);
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            partySize = characterController.GetPartySize(),
            mapBoundary = Object.FindAnyObjectByType<CinemachineConfiner>().m_BoundingShape2D.gameObject.name,
            inventorySaveData = inventoryController.GetInventoryItems(),
            abilitySaveData = abilityController.SaveAbilities(characterController.GetPartySize()),
            characterSaveData = characterController.GetCharacterData(),
            chestSaveData = GetChestsState(),
            characterUnitData = GetCharacterUnitData(),
            //HowManyPlayers
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }

    private List<ChestSaveData> GetChestsState()
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>();
        foreach(Chest chest in chests){
            ChestSaveData chestSaveData = new ChestSaveData{
                chestID = chest.chestID,
                isOpened = chest.isOpened,
            };
            chestStates.Add(chestSaveData);
        }
        return chestStates;
    }

    private List<UnitData> GetCharacterUnitData()
    {
        List<UnitData> characterStatData = new List<UnitData>();
        GetUnits();

        foreach(CharacterUnit characters in units){
            UnitData characterUnitData = new UnitData{
                MaxPP = characters.maxPP,
                CurrentPP = characters.currentPP,

                Level = characters.currentLevel,

                MaxHP = characters.maxHP,
                CurrentHP = characters.currentHP,

                characterID = characters.ID,
            };
            characterStatData.Add(characterUnitData);
        }
        return characterStatData;
        
    }

    public void LoadGame()
    {
        if(File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            //Change to send position to charcater controller 
            

            Object.FindAnyObjectByType<CinemachineConfiner>().m_BoundingShape2D = GameObject.Find(saveData.mapBoundary).GetComponent<PolygonCollider2D>();
            
            bool ready = inventoryController.MakeInventories(saveData.partySize, saveData.characterSaveData);
            //print("Number of Inventories Set");
            if(ready){
                inventoryController.SetInventoryItems(saveData.inventorySaveData);
            }
            //print("Items in Inventory Sent");
            spawnController.startingPosition = saveData.playerPosition;
            characterController.SendCharactrModels(saveData.partySize, saveData.characterSaveData); //Spawn in currently unlocked characters
            characterController.SendCharacterUnits(saveData.characterSaveData);

            abilityController.SetAbilityItems(saveData.abilitySaveData);

            LoadChestStates(saveData.chestSaveData);
            LoadCharacterData(saveData.characterUnitData);
        }
        else
        {
           // print("No Current Save");
            SaveGame();
            inventoryController.MakeInventories(1, new List<CharacterSaveData>());
            inventoryController.SetInventoryItems(new List<InventorySaveData>());
        }
    }

    private void LoadCharacterData(List<UnitData> characterStats)
    {
        GetUnits();

       // print("Method Activated");

        foreach(CharacterUnit unit in units){
            UnitData characterData = characterStats.FirstOrDefault(c => c.characterID == unit.ID);

            if(characterData != null){

                unit.currentLevel = characterData.Level;
                
                unit.maxHP = characterData.MaxHP;
                unit.currentHP = characterData.CurrentHP;

                unit.maxPP = characterData.MaxPP;
                unit.currentPP = characterData.CurrentPP;
            }
        }
    }

    private void LoadChestStates(List<ChestSaveData> chestStates)
    {
        foreach(Chest chest in chests){
            ChestSaveData chestSaveData = chestStates.FirstOrDefault(c => c.chestID == chest.chestID);

            if(chestSaveData != null){
                chest.SetOpened(chestSaveData.isOpened);
            }
        }
    }
}
