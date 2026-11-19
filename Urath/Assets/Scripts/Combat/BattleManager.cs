using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    //private Unit currentEnemy;
    [SerializeField] CharacterElementController characterElementHandler;
    [SerializeField] private battleSystem enemyController;
    [SerializeField] BattleUI battleUIHandler;
    StatsManager statsHandler;
    [SerializeField] GameObject dialogueBox;
    List<string> names = new List<string>();
    List<int> cost = new List<int>();
    public int partySize;
    private int currentTurn = -1;

    CharacterTurns characterManager;

    public static BattleManager Instance { get; private set; }
    
    private void Awake()
    {
        // Check if an instance already exists in the scene
        if (Instance != null && Instance != this)
        {
            // If a duplicate is found, destroy this object and exit
            Destroy(gameObject);
            return;
        }

        // Assign this object as the definitive instance
        Instance = this;
        
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        enemyController = GetComponent<battleSystem>();

        statsHandler = GetComponent<StatsManager>();
        characterManager = GetComponent<CharacterTurns>();
        characterElementHandler = UnityEngine.Object.FindAnyObjectByType<CharacterElementController>();

        //ResetHealth();
    }

    public void AddUnit(GameObject obj){
        GameObject newObj = Instantiate(obj, transform);
        CharacterUnit unit = newObj.GetComponent<CharacterUnit>();
        statsHandler.characterUnits.Add(unit);
    }

    void SetUp()
    {
        SceneManager.LoadScene(1);
    }

    public void StartBattle(Unit unit, Sprite sprite, VideoClip video)
    {
        partySize = characterElementHandler.GetPartySize();

        PauseController.SetPause(true);
        //called by Enemy Controller after he hits the player
        GameObject obj = Instantiate(unit.gameObject, transform);
        statsHandler.enemy = obj.GetComponent<Unit>();
        statsHandler.enemyClip = video;
        statsHandler.enemySprite = sprite;
        enemyController.turnNumber = partySize;

        SetUp();
        //battleUIHandler.ShowBattleArt(statsHandler.enemy, sprite, video);
        //SendStatData();
    }
    

    public void EnemyAttacked(int action, string name, int whosHit)
    {
        string charName ="";
        //print(action);

        bool alive = characterManager.CheckLife(statsHandler.characterUnits[whosHit]);

        if(!alive){
            //if the character that was chosen is dead, chose another character
            enemyController.random = 0;
            enemyController.EnemyTurn(statsHandler.enemy);
        }
        else{
            bool canTakeDamage = statsHandler.characterUnits[whosHit].TakeDamage(action);
            charName = statsHandler.characterUnits[whosHit].unitName;
            CharacterUnit unit = statsHandler.characterUnits[whosHit];
            print("whosHIT is " + whosHit);
            battleUIHandler.UpdateBattleHUD(whosHit, unit);

            if(canTakeDamage){
                //true means player is now dead
                battleUIHandler.EnemyKilledPlayer(name, charName);
            }
            if(!canTakeDamage){
                //player lives
                battleUIHandler.EnemyAction(name, charName);
            }
        }
    }

    public void EnemyDied()
    {
        battleUIHandler.YouWon();
        //StartCoroutine(Wait(1));
        battleUIHandler.HideBattleUI();
        PauseController.SetPause(false);
        //later will tell characterManager to update each unit and calculate additions;
    }

    public void RanFromBattle()
    {
        //StartCoroutine(Wait(1));
        battleUIHandler.HideBattleUI();
        PauseController.SetPause(false);
    }

    public void EnemyActionCompleted()
    {
        PlayerTurns();
        enemyController.random = 0;  
        Debug.Log("Enemy Action was completed");
    }

    void HudOverlay(int hudShow)
    {
        foreach(BattleHud hud in battleUIHandler.currentHuds){
            hud.PlayersDone();
        }

        battleUIHandler.currentHuds[hudShow].LightUp();
    }
    
    public void PlayerTurns()
    {
        currentTurn += 1;

        if(currentTurn == partySize){
            PlayerFinished();
            return;
        }

        battleUIHandler.ShowBattleInteractions();
        HudOverlay(currentTurn);
        bool commence = characterManager.CheckLife(statsHandler.characterUnits[currentTurn]);
        if(commence){
            MakeList(statsHandler.characterUnits[currentTurn]);
            StartCoroutine(Wait(1));
            battleUIHandler.UpdateAbilites(names, cost);
        }
    }
    
    void Update()
    {
        print("current turn is " + currentTurn);
        print("playerSize is " + partySize);
    }

    IEnumerator Wait(float time)
    {
        yield return new WaitForSeconds(time);
    }
    

    void MakeList(CharacterUnit unit)
    {
        //add list for ability pp ints
        foreach (Abilities move in unit.blessings)
           {
                string ability = move.abilityName;
                int abil = move.abilityCost;
                names.Add(ability);
                cost.Add(abil);
                //Debug.Log(ability);
                //add it to get int pp value 

           }
        StartCoroutine(CleanUp(names, cost));
        //call clean up for int 
    }

    IEnumerator CleanUp(List<string> junk, List<int> junk2)
    {   
        yield return new WaitForSeconds(0.05f);
        junk.Clear();
        junk2.Clear();
    }

    public void PlayerFinished()
    {
        print("player finished");
        enemyController.EnemyTurn(statsHandler.enemy);
        currentTurn = -1;
        if(!battleUIHandler){
            battleUIHandler = UnityEngine.Object.FindAnyObjectByType<BattleUI>();
        }
    }

    public void TeamDied()
    {
        battleUIHandler.YouLost();
        StartCoroutine(Wait(1));
        battleUIHandler.HideBattleUI();
        PauseController.SetPause(false);
    }

    public void ChosenAbilityName(string buttonName, int ppCost)
    {
        //called by ability button once pressed 
        CharacterUnit person = statsHandler.characterUnits[currentTurn];

        bool canUse = statsHandler.characterUnits[currentTurn].UseAbility(ppCost);

        if(canUse){
            enemyController.random = 0;
            GetAbilityDmg(person, buttonName);
            battleUIHandler.UpdateBattleHUD(currentTurn, statsHandler.characterUnits[currentTurn]);
        }
        if(!canUse){
            battleUIHandler.HideMoves();
            battleUIHandler.FailedAbility(buttonName); //being called
        }
    }
    
    public void ChosenAbilityDamage(int damage)
    {
        enemyController.MoveSelected(damage);
    }

    void GetAbilityDmg(CharacterUnit unit, string ability)
    {

        foreach(Abilities abil in unit.blessings){
            if(abil.abilityName == ability){
                int damage = abil.leastDamage;
                enemyController.MoveSelected(damage);
                battleUIHandler.HideMoves();
                battleUIHandler.HideBattleInteracitons(); 
                battleUIHandler.DisplayDamage(ability, damage, unit.unitName); //showing ability dmg
            }
        }
    }
    
    public void NextPlayerTurn()
    {
        //print(currentTurn);
        PlayerTurns(); 
    }

    public void EquipArmor(int defense, int who)
    {
        CharacterUnit person = statsHandler.characterUnits[who];
        //get secondary int from item action and use to determ character from stat manager
        //add denfense to a charater
    }

    public void Heal(int healthGain, int who)
    {
        print("Healed");
        CharacterUnit person = statsHandler.characterUnits[who];
        person.currentHP += healthGain;
        if (person.currentHP > person.maxHP)
        {
            person.currentHP = person.maxHP;
        }
        //get secondary int from item action to determine character
        //add defense to a character 
    }

    public void AddAbility(Abilities newAbility, int who, GameObject abilityItem)
    {
        CharacterUnit person = statsHandler.characterUnits[who];
        if (person.blessings.Count < 5){
            person.blessings.Add(newAbility);
            Destroy(abilityItem);
        }

        else{
            dialogueBox.SetActive(true);
            MakeList(person);
            ItemPickUpUIController add = dialogueBox.GetComponent<ItemPickUpUIController>();
            add.displayAbilities(newAbility, names, abilityItem, person);
        }
    }

    public void ReplacePlayerAbility(string oldAbility, CharacterUnit unit, GameObject invItem, Abilities newAbility)
    {
        foreach(Abilities abil in unit.blessings){
            if(abil.abilityName == oldAbility){
                unit.blessings.Remove(abil);
                unit.blessings.Add(newAbility);
                Destroy(invItem);
            }
        }
    }

    //create a script to start the enemies next turn and only do so if all players are not dead
}
