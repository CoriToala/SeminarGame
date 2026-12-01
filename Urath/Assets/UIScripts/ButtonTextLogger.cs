using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ButtonTextLogger : MonoBehaviour
{
  
    BattleManager battleHandler;
    [SerializeField]ItemPickUpUIController abilityAdder;


    void Start()
    {
      battleHandler = UnityEngine.Object.FindAnyObjectByType<BattleManager>();
      abilityAdder = UnityEngine.Object.FindAnyObjectByType<ItemPickUpUIController>();
    }
    
    public void OnBattleButton()
    {
        TextMeshProUGUI myText = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        string name = myText.text;

        TextMeshProUGUI ppText = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        string ppString = ppText.text;

        if(int.TryParse(ppString, out int ppCost)){
            battleHandler.ChosenAbilityName(name, ppCost);
            print(name);
            print(ppCost);
        }
        else{
            battleHandler.ChosenAbilityName(name, 0);
        }
    }

    public void OnDialogueButton()
    {
        TextMeshProUGUI myText = GetComponentInChildren<TextMeshProUGUI>();
        string name = myText.text;
        Debug.Log(name);
        abilityAdder.replaceAbility(name);
    }
}
