using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityController : MonoBehaviour
{
    private AbilityDictionary abilityDictionary;
    private StatsManager statsHandler;
    //[SerializeField] private GameObject[] characterUnits;

    void Start()
    {
        abilityDictionary = Object.FindAnyObjectByType<AbilityDictionary>();
        statsHandler = Object.FindAnyObjectByType<StatsManager>();
    }

    public List<AbilitySaveData> SaveAbilities(int partySize)
    {
        List<AbilitySaveData> abilData = new List<AbilitySaveData>();
        
            //need to go through each inventory
            for (int i = 0; i < partySize; i++)
            {
                if (statsHandler.characterUnits[i] != null){
                    CharacterUnit unit = statsHandler.characterUnits[i];
                    foreach(GameObject ability in unit.blessings)
                    {
                        Abilities abil = ability.GetComponent<Abilities>();

                        //abilData.Add(new AbilitySaveData { abilityID = abil.ID, whosSpell = i });
                        //Dean: In general you're not supposed to create Monobehaviour scripts or inherented scripts with new
                        //Instead AddComponent() should be used.
                        
                        abilData.Add(new AbilitySaveData { abilityID = abil.ID, whosSpell = i});
                        //AbilitySaveData tempAbilityData = abilityList.GetComponent<AbilitySaveData>();
                        //tempAbilityData.abilityID = abil.ID;
                        //tempAbilityData.whosSpell = i;
                        //abilData.Add(tempAbilityData);

                        //Debug.Log("Saved Data: Object Number " + abil.ID.ToString());
                        //Debug.Log("Saved Data: Person Number " + i.ToString());
                    }
                }
            }
            return abilData;
        
    }

    public void SetAbilityItems(List<AbilitySaveData> abilityData)
    {
        foreach (CharacterUnit unit in statsHandler.characterUnits)
        {
           //Unit unit = obj.GetComponent<Unit>();
           unit.blessings.Clear();
           //Debug.Log("Cleared");
        }


        //StartCoroutine(Wait(abilityData));
        foreach(AbilitySaveData data in abilityData)
        {
            //print(data);
            //Debug.Log("Sent Data: Object Number" + data.abilityID.ToString());

            //Debug.Log("Sent Data: Person Number " + data.whosSpell.ToString());
            UpdateAbilities(data);
        }
    }

    public void UpdateAbilities(AbilitySaveData data)
    {
        //StartCoroutine(Wait());
            //print("Updated spells for " + data.whosSpell.ToString());
            CharacterUnit unit = statsHandler.characterUnits[data.whosSpell];
            GameObject abilityPrefab = abilityDictionary.GetAbilityPrefab(data.abilityID);
            if(abilityPrefab != null)
            {
                //Debug.Log("Updated spells for " + data.whosSpell.ToString());
                
                unit.blessings.Add(abilityPrefab);
            }
    }
}
