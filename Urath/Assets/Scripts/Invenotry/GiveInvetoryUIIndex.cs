using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GiveInvetoryUIIndex : MonoBehaviour
{   
    [SerializeField] ItemActions itemActions;
    [SerializeField] TextMeshProUGUI myText;
    
    
    public void GiveIndex()
    {
        Transform myBtn = transform.parent?.parent;
        Transform myItem = myBtn.parent?.parent;
        itemActions = myItem.gameObject.GetComponent<ItemActions>();
        //instead of giving postion we will give name
        myText = GetComponentInChildren<TextMeshProUGUI>();
        string name = myText.text;
        //int position = transform.GetSiblingIndex();
        itemActions.GiveTo(name);
    }
}
