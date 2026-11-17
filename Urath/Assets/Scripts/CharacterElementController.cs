using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterElementController : MonoBehaviour
{
    int partyNumber = 0;
    [SerializeField] BattleManager battleHandler;
    
    //make so battle hander tells the enemy unit that it can't hit characters above that number 
    [SerializeField] private SnakeManager spawnController;
    [SerializeField] private List<GameObject> characterModels = new List<GameObject>();
    [SerializeField] private List<GameObject> characterUnits = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        spawnController = Object.FindAnyObjectByType<SnakeManager>();
        battleHandler = Object.FindAnyObjectByType<BattleManager>();
    }

    public List<CharacterSaveData> GetCharacterData()
    {
        List<CharacterSaveData> characterData = new List<CharacterSaveData>();
        partyNumber = spawnController.gameObject.transform.childCount;
        if(partyNumber > 0){
            for (int i = 0; i < partyNumber; i++ ){
                GameObject child = spawnController.gameObject.transform.GetChild(i).gameObject;
                characterData name = child.GetComponent<characterData>();

                characterData.Add(new CharacterSaveData { who = name.who, partyOrder = i, myUnit = name.unit });
            }
            return characterData;
        }
        else{
            print("Only 1 Migi");
            return null;
        }
        //will report snake manager body size 
            // all will report their sibling index as their party number (0 based so it works)
            //
    } 

    public int GetPartySize()
    {
        partyNumber = spawnController.gameObject.transform.childCount;
        print(partyNumber);
        return partyNumber;
    }

    // Update is called once per frame
    public void AddCharacterInformation(GameObject newCharacter)
    {
        spawnController.bodyParts.Add(newCharacter);
        //Update inventory size 

        //Tell Battle HUD not to show this hud
    }

    public void SendCharactrModels(int size, List<CharacterSaveData> characterData)
    {
        //print(size);

            foreach(CharacterSaveData data in characterData){
                GameObject obj = characterModels[data.partyOrder];
                spawnController.bodyParts.Add(obj); 
            }

           // int body = 
            if(size == spawnController.bodyParts.Count){
                spawnController.Begin();
            }
        
    }

    public void SendCharacterUnits(List<CharacterSaveData> data){
        foreach(CharacterSaveData characterData in data){
            //print(characterData.characterID);
            GameObject match = characterUnits[characterData.partyOrder];
            //GameObject obj = Instantiate(match, transform);
            battleHandler.AddUnit(match);
        }
    }
}
