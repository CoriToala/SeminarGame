using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class BattleUI : MonoBehaviour
{
    [SerializeField] private DialogueController dialogueHandler;
    [SerializeField] private Button dialogueBtn;
    [HideInInspector] public Unit enemy;
    [SerializeField] private Image enemyImage;

    [SerializeField] private GameObject abilityInputsParent;
    [SerializeField] private GameObject abilityBtnPrefab;

    [SerializeField] public List<BattleHud> currentHuds = new List<BattleHud>();

    [SerializeField] private GameObject normalInputs;
    [SerializeField] private GameObject hudPrefab;
    [SerializeField] private GameObject battleHudParent;
    [SerializeField]private BattleBackground backgroundHandler;
    private bool isTyping;


    [SerializeField] BattleManager battleHandler;
    [SerializeField] StatsManager statsHandler;
    private int random = 0;

    void Start()
    {
        //this.gameObject.SetActive(false);
        normalInputs.SetActive(false);
        abilityInputsParent.SetActive(false);

        battleHandler = UnityEngine.Object.FindAnyObjectByType<BattleManager>();
        battleHandler.battleUIHandler = this;
        statsHandler = UnityEngine.Object.FindAnyObjectByType<StatsManager>();
        
        dialogueHandler.ShowDialogueUI(true);

        //backgroundHandler = UnityEngine.Object.FindAnyObjectByType<BattleBackground>();
        ShowBattleArt();
    }


    public void HideBattleInteracitons()
    {
        this.gameObject.SetActive(true);
        normalInputs.SetActive(false);
    }

    public void ShowBattleInteractions()
    {
        normalInputs.SetActive(true);
    }

    public void HideBattleUI()
    {
        abilityInputsParent.SetActive(false);
        normalInputs.SetActive(false);
        this.gameObject.SetActive(false);
    }

    public void HideMoves()
    {
        abilityInputsParent.SetActive(false);
    }

    public void ShowBattleArt()
    {
        this.gameObject.SetActive(true);
        normalInputs.SetActive(false);
        HideMoves();
        SetEnemyImage(statsHandler.enemySprite);
        enemy = statsHandler.enemy;

        backgroundHandler.PlayVideo(statsHandler.enemyClip);

        foreach(CharacterUnit unit in statsHandler.characterUnits){
            MakeBattleHuds(unit);
        }
        
        StartText();
    }

    void MakeBattleHuds(CharacterUnit unit)
    {
        GameObject obj = Instantiate(hudPrefab, battleHudParent.transform);
        BattleHud newHud = obj.GetComponent<BattleHud>();
        currentHuds.Add(newHud);
        newHud.SetHUD(unit);
    }

    public void UpdateBattleHUD(int which, CharacterUnit unit)
    {
        currentHuds[which].SetHUD(unit);
    }

    void SetEnemyImage(Sprite newSprite)
    {
        enemyImage.sprite = newSprite;
    }

    IEnumerator MovetoCombat()
    {
       yield return new WaitForSeconds(1f);
       battleHandler.PlayerFinished();
       random = 0;
       //print("Battle Handler Player Finished Called");
    }

    void CommenceBattle()
    {
        dialogueBtn.onClick.RemoveListener(CommenceBattle);
        //print("Battle Handler Player Finished Called");
        battleHandler.PlayerFinished();
        random = 0;
    }

    void StartText()
    {
        //print("Start Text Called");
        string opt1 = "A wild " + statsHandler.enemy.unitName + " appeared!";
        string opt2 = statsHandler.enemy.uniqueMessage;
        if(random == 0){
            random = UnityEngine.Random.Range(1, 3);
            if(random == 1){
                StartCoroutine(TypeLine(opt1));
                //print(opt1);
            }
            else{
                StartCoroutine(TypeLine(opt2));
                //print(opt2);
            }
        }

        dialogueBtn.onClick.AddListener(CommenceBattle);

        //StartCoroutine(MovetoCombat());
    }

    public void FailedAbility(string name)
    {
        StartCoroutine(TypeLine("You dont have enough Power Points to use " + name));
    }

    public void UpdatePP(int which, CharacterUnit unit)
    {
        currentHuds[which].SetPP(unit.currentPP);
    }

    public void DisplayDamage(string abilName, int damage, string charName)
    {
        StartCoroutine(TypeLine(charName + " used " + abilName + " doing " + damage.ToString() + " damage  to " + enemy.unitName));
        dialogueBtn.onClick.AddListener(PlayerTurn);
    }

    void PlayerTurn()
    {
        print("playerturn");
        dialogueBtn.onClick.RemoveListener(PlayerTurn);
        battleHandler.NextPlayerTurn();
    }

    public void YouWon()
    {
        StartCoroutine(TypeLine("CONGRATULATIONS"));
        dialogueBtn.onClick.AddListener(ReturnToScene);
       // HideBattleUI();
    }

    void ReturnToScene()
    {
        dialogueBtn.onClick.RemoveListener(ReturnToScene);
        SceneManager.LoadScene(0);
    }

    public void YouLost()
    {
        StartCoroutine(TypeLine("You Lost. Better luck next time."));
        //HideBattleUI();
    }

    IEnumerator WaitToDoPlayerAction()
    {
        yield return new WaitForSeconds(2f);
        battleHandler.EnemyActionCompleted();

    }
    
    public void EnemyKilledPlayer(string attackUsed, string name)
    {
        StartCoroutine(TypeLine(enemy.unitName + " killed " + name + " using an " + attackUsed));
        dialogueBtn.onClick.AddListener(EnemyFought);
    }

    void EnemyFought()
    {
        dialogueBtn.onClick.RemoveListener(EnemyFought);
        battleHandler.EnemyActionCompleted();
    }

    public void EnemyAction(string attackUsed, string name)
    {
        StartCoroutine(TypeLine(enemy.unitName + " attacks " + name + " using an " + attackUsed));
        dialogueBtn.onClick.AddListener(EnemyFought);
        //StartCoroutine(WaitToDoPlayerAction());
    }

    public void UpdateAbilites(List<string> movesNames, List<int> moveCost) 
    {
        int count = abilityInputsParent.transform.childCount;
        for( int i = 1; i < count; i++){
            Transform child = abilityInputsParent.transform.GetChild(i);
            Destroy(child.gameObject);
        }

        for (int i = 0; i < movesNames.Count; i++){

                GameObject btn = Instantiate(abilityBtnPrefab, abilityInputsParent.transform);

                btn.transform.SetSiblingIndex(0);
                Transform btntextObj = btn.transform.GetChild(0);
                Transform pptextObj = btn.transform.GetChild(1);
                TextMeshProUGUI ppText = pptextObj.gameObject.GetComponent<TextMeshProUGUI>();
                ppText.text = moveCost[i].ToString();
                TextMeshProUGUI btnText = btntextObj.gameObject.GetComponent<TextMeshProUGUI>();
                btnText.text = movesNames[i];
            }
            //instantiate a btn for each ability 
        
    }

    public void OnAttackButton()
    {
        abilityInputsParent.SetActive(true);
    }

    public void onNoMoves()
    {
        abilityInputsParent.SetActive(false);
    }

    public void OnRunButton()
    {
        StartCoroutine(TypeLine("You ran away like a coward"));
        //battleHandler.RanFromBattle();
        //HideBattleUI();
    }

    IEnumerator TypeLine(string line)
    {
        //print(line);
        isTyping = true;
        dialogueHandler.SetDialogueText("");

        foreach(char letter in line){
            dialogueHandler.SetDialogueText(dialogueHandler.dialogueText.text += letter);
            yield return new WaitForSeconds(0.04f);
        }

        isTyping = false;
    }
}
