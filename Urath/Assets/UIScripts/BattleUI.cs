using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;
using UnityEngine.Video;

public class BattleUI : MonoBehaviour
{

    [HideInInspector] public Unit enemy;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Image enemyImage;
    [SerializeField] private Image background;

    [SerializeField] private GameObject abilityInputsParent;
    [SerializeField] private GameObject abilityBtnPrefab;

    [SerializeField] public List<BattleHud> currentHuds = new List<BattleHud>();

    [SerializeField] private GameObject normalInputs;
    [SerializeField] private GameObject hudPrefab;
    [SerializeField] private GameObject battleHudParent;
    [SerializeField]private BattleBackground backgroundHandler;


    [SerializeField] BattleManager battleHandler;
    [SerializeField] StatsManager statsHandler;
    private int random = 0;

    void Start()
    {
        //this.gameObject.SetActive(false);
        normalInputs.SetActive(false);
        abilityInputsParent.SetActive(false);

        battleHandler = UnityEngine.Object.FindAnyObjectByType<BattleManager>();
        statsHandler = UnityEngine.Object.FindAnyObjectByType<StatsManager>();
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
    }

    void StartText()
    {
        string opt1 = "A wild " + statsHandler.enemy.unitName + " appeared!";
        string opt2 = statsHandler.enemy.uniqueMessage;
        if(random == 0){
            random = UnityEngine.Random.Range(1, 3);
            if(random == 1){
                dialogueText.text = opt1;
            }
            else{
                dialogueText.text = opt2;
            }
        }
        StartCoroutine(MovetoCombat());
    }

    public void FailedAbility(string name)
    {
        dialogueText.text = "You dont have enough Power Points to use " + name;
    }

    public void DisplayDamage(string abilName, int damage, string charName)
    {
        dialogueText.text = charName + " used " + abilName + " doing " + damage.ToString() + " damage  to " + enemy.gameObject.name;
    }

    public void YouWon()
    {
        dialogueText.text = "CONGRATULATIONS!";
        HideBattleUI();
    }

    public void YouLost()
    {
        dialogueText.text = "You Lost. Better luck next time.";
        HideBattleUI();
    }

    IEnumerator WaitToDoPlayerAction()
    {
        yield return new WaitForSeconds(2f);
        battleHandler.EnemyActionCompleted();

    }

    public void EnemyAction(string attackUsed, string name)
    {
        dialogueText.text = enemy.unitName + " attacks " + name + " using an " + attackUsed;
        StartCoroutine(WaitToDoPlayerAction());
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
        dialogueText.text = "you ran away like a coward";
        battleHandler.RanFromBattle();
        HideBattleUI();
    }
}
