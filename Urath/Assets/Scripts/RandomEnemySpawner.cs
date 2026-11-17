using UnityEngine;

public class RandomEnemySpawner : MonoBehaviour
{

    private EnemyDictionary enemyDictionary;

    //read a random enemy dictionary 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
       if(transform.childCount > 0){
            foreach(Transform child in transform){
                Destroy(child.gameObject);
            }
       } 

        enemyDictionary = FindAnyObjectByType<EnemyDictionary>();

       MakeRandomEnemy();
    }

    // Update is called once per frame
    void MakeRandomEnemy()
    {
        int random = Random.Range(0, enemyDictionary.dic.Count);
        Instantiate(enemyDictionary.dic[random], transform);
    }
}
