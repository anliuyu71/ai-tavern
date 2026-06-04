using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameApp : MonoBehaviour
{
    [SerializeField] private GameLoopController gameLoopController;
    [SerializeField] private NpcManager npcManager;
    [SerializeField] private SchedulePlanner schedulePlanner;
    private void Start()
    {
        Initialize();
        StartNewGame();
        
    }
    private void Initialize()
    {
        //先留空，后面系统变多再把初始化的东西放在这里
        npcManager.Initialize();
    }
    private void StartNewGame()
    {
        gameLoopController.StartNewGame();
    }
}
