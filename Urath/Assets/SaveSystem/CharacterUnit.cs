using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CharacterUnit : MonoBehaviour
{
    [SerializeField] public List<Abilities> blessings = new List<Abilities>();
    
    public int currentLevel;
    public string unitName;
    public int maxHP;
    public int currentHP;
    public int maxPP;
    public int currentPP;

    public int ID;

    public bool TakeDamage(int dmg)
    {
        currentHP -= dmg;

        if(currentHP <= 0){
            currentHP = 0;
            return true;
        }
        else
            return false;
    }

    public bool UseAbility(int points)
    {
        int temp = currentPP - points;
            if(temp < 0 ){
                return false;
            }
            else{
                currentPP -= points;
                return true;
            }
    }
}
