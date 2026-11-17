using UnityEngine;

[System.Serializable]
public class CharacterSaveData
{
    public string who;
    public int partyOrder; //can not be 0 as that is starting charcater
    public CharacterUnit myUnit;
    //dictates order in battle manager, tab manager, snake manager, and spawn 
}
