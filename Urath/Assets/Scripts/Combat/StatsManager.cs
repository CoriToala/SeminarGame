using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Video;

public class StatsManager : MonoBehaviour
{
    
    public static StatsManager Instance { get; private set;}
    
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

    public List<CharacterUnit> characterUnits = new List<CharacterUnit>();

    public Unit enemy;
    public VideoClip enemyClip;
    public Sprite enemySprite;
}
