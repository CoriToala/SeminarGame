using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleHud : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI ppValue;
    public TextMeshProUGUI healthValue;
    public Image myImage;

    void Awake()
    {
        healthValue.text = string.Empty;
        ppValue.text = string.Empty;
    }

    public void SetHUD(CharacterUnit unit)
    {
        nameText.text = unit.unitName;
        healthValue.text = unit.currentHP.ToString();
        ppValue.text = unit.currentPP.ToString();
    }

    public void SetHP(int hp)
    {
        healthValue.text = hp.ToString(); 
    }

    public void SetPP(int pp)
    {
        ppValue.text = pp.ToString();
    }

    public void PlayersDone()
    {
        myImage.color = Color.grey;
    }

    public void LightUp()
    {
        myImage.color = Color.white;
    }
}
