using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameApp : MonoBehaviour
{
    [SerializeField] private GameLoopController gameLoopController;
    [SerializeField] private NpcManager npcManager;
    [SerializeField] private SchedulePlanner schedulePlanner;

    [SerializeField] private EventDirector eventDirector;

    private WorldState worldState;
    public WorldState WorldState => worldState;
    private void Start()
    {
        Initialize();
        StartNewGame();     
    }
    private void Initialize()
    {
        //先留空，后面系统变多再把初始化的东西放在这里
        worldState = new WorldState();
        SeedInitialFacts();

        npcManager.Initialize();
        eventDirector.Initialize();
        gameLoopController.Initialize(worldState,eventDirector);
    }

    private void SeedInitialFacts()
    {
        worldState.AddFact(new FactRecord
        {
            FactId = "tom_tool_broken",
            Description = "托姆的锄头坏了",
            CreatedDay = 1,
            IsPublic = true,
            RelatedNpcIds = new List<string> { "tom" }
        });
        worldState.AddFact(new FactRecord
        {
            FactId = "tavern_wood_low",
            Description = "酒馆木柴库存不足",
            CreatedDay = 1,
            IsPublic = true,
            RelatedNpcIds = new List<string> { "marian" }
        });

        worldState.AddFact(new FactRecord
        {
            FactId = "hade_old_injury",
            Description = "哈德右手旧伤发作",
            CreatedDay = 1,
            IsPublic = false,
            RelatedNpcIds = new List<string> { "hade" }
        });

        worldState.AddFact(new FactRecord
        {
            FactId = "yourike_owes_wine_money",
            Description = "尤里克赊下酒钱",
            CreatedDay = 1,
            IsPublic = true,
            RelatedNpcIds = new List<string> { "yourike", "marian" }
        });

        worldState.AddFact(new FactRecord
        {
            FactId = "sailun_has_old_map_fragment",
            Description = "塞伦持有旧地图碎片",
            CreatedDay = 1,
            IsPublic = false,
            RelatedNpcIds = new List<string> { "sailun" }
        });

        worldState.AddFact(new FactRecord
        {
            FactId = "north_forest_has_strange_sound",
            Description = "北边树林有怪声",
            CreatedDay = 1,
            IsPublic = true,
            RelatedNpcIds = new List<string>()
        });
    }

    private void StartNewGame()
    {
        gameLoopController.StartNewGame();
    }
}
