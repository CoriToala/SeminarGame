using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CharacterTurns : MonoBehaviour
{
    public bool CheckLife(CharacterUnit unit)
    {
       if(unit.currentHP > 0 ){
        print("player is alive");
            return true;
       }
       else{
        print("Player is dead");
        return false;
       }
    }
}
