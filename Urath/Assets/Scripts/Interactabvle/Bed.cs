using UnityEngine;

public class Bed : MonoBehaviour, Interactable
{
    private SaveController saveHandler;
    private CharacterUnit[] units;
    private ItemPickUpUIController dialogueHandler;

    void Start()
    {
        saveHandler = FindAnyObjectByType<SaveController>();
        dialogueHandler = FindAnyObjectByType<ItemPickUpUIController>();
    }


    public bool CanInteract()
    {
        print("can interact is true");
        return false;
    }

    public void Interact()
    {
        units = Object.FindObjectsByType<CharacterUnit>(FindObjectsSortMode.None);

        foreach(CharacterUnit unit in units){
            unit.currentPP = unit.maxPP;
            unit.currentHP = unit.maxHP;
        }
        dialogueHandler.SavingGame();
        Save();
    }

    private void Save()
    {
        saveHandler.SaveGame();
    }
}
