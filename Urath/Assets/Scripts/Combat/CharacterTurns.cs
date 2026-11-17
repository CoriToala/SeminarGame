using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CharacterTurns : MonoBehaviour
{
    public bool CheckLife(CharacterUnit unit)
    {
       if(unit.currentHP > 0 ){
            return true;
       }
       else{
        return false;
       }
    }
}
