using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class battleSystem : MonoBehaviour
{    
    Unit enemyUnit;

    public int turnNumber;
    public int random = 0;

    [SerializeField] BattleManager battleHandler;

    void Start()
    {
        battleHandler = Object.FindAnyObjectByType<BattleManager>();
    }

    public static battleSystem Instance { get; private set; }
    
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

    public void EnemyTurn(Unit unit)
    {    
       // print("Called Enemy Turn");
        enemyUnit = unit;
        string name = unit.ChosenAttackName();
        int attackDamage = unit.ChosenAttack();

        if(random == 0){
            random = Random.Range(0, turnNumber);
            //Debug.Log("Enemy Controller Picked a Random Attack");
            battleHandler.EnemyAttacked(attackDamage, name, random);
            unit.ResetRandom();
        }
    }


    public void MoveSelected(int damage)
    {
        //call this through battle Manager after player picks move
        CheckEnemyDead(damage, enemyUnit);
    }

    void CheckEnemyDead(int dmg, Unit unit)
    {
        bool isDead = unit.TakeDamage(dmg);
        if(isDead)
        {
            battleHandler.EnemyDied();
            unit.EnemyDied();
        }
        else
        {
            battleHandler.EnemyActionCompleted();
        } 
    }

    
}
