using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLoopController : MonoBehaviour
{
    [SerializeField] private TimeSystem timeSystem;
    [SerializeField] private PlayerActionQuota playerActionQuota;
    [SerializeField] private MainHudView mainHudView;

    [SerializeField] private NpcManager npcManager;
    [SerializeField] private SchedulePlanner schedulePlanner;
    [SerializeField] private PresenceResolver presenceResolver;
    [SerializeField] private NpcRosterView npcRosterView;

    [SerializeField] private EventPanelView eventPanelView;

    [SerializeField] private DailyLogSystem dailyLogSystem;
    [SerializeField] private DailySummaryView dailySummaryView;

    private WorldState worldState;
    private EventDirector eventDirector;

    public WorldState CurrentWorldState=>worldState;
    public IReadOnlyList<NpcRuntimeState> CurrentPresentNpcs=>npcRosterView.CurrentPresentNpcs;
    public int CurrentDay => timeSystem.CurrentDay;
    public string CurrentSlotText => timeSystem.GetCurrentSlotText();

    //将启动放到GameApp中
    //private void Start()
    //{
    //    StartNewGame();
    //}
    private void Awake()
    {
        if (dailySummaryView != null && dailySummaryView.CloseButton != null)
        {
            dailySummaryView.CloseButton.onClick.AddListener(OnCloseSummaryClicked);
        }
    }
    private void OnCloseSummaryClicked()
    {
        if (dailySummaryView != null)
        {
            dailySummaryView.Hide();
        }
    }
    public void Initialize(WorldState worldState,EventDirector eventDirector)
    {
        this.worldState = worldState;
        this.eventDirector = eventDirector;
    }
    public void StartNewGame()
    {
        timeSystem.StartNewGame();
        StartDay();
    }
    //推进下一个时间段，可能是同一天的下一个时间段，也可能是下一天的第一个时间段
    public void AdvanceTimeSlot()
    {
        int previousDay = timeSystem.CurrentDay;
        timeSystem.AdvanceSlot();

        if(timeSystem.CurrentDay != previousDay)
        {
            FinishPreviousDay(previousDay);
            StartDay();
            ShowPreviousDaySummary(previousDay);
            return;
        }
        RefreshState();
    }
    private void FinishPreviousDay(int previousDay)
    {
        if (dailyLogSystem == null)
        {
            return;
        }

        dailyLogSystem.FinishCurrentDay();
        Debug.Log($"第 {previousDay} 天结束，已整理当日总结。");
    }

    private void ShowPreviousDaySummary(int previousDay)
    {
        if (dailyLogSystem == null || dailySummaryView == null)
        {
            return;
        }

        dailySummaryView.Show(previousDay, dailyLogSystem.LastDaySummaryEntries);
        Debug.Log($"第 {previousDay} 天总结面板已弹出。");
    }
    //对UI进行更新
    /// <summary>
    /// 刷新顶部 HUD
    /// 算当前在场 NPC
    /// 刷新 NPC 列表
    /// 解析当前时段事件
    /// 打印主/次事件日志
    /// </summary>
    private void RefreshState()
    {
        RefreshHud();

        List<NpcRuntimeState> presentNpcs = presenceResolver.ResolvePresenceNpcs(
            timeSystem.CurrentSlot,
            npcManager.RuntimesStates
            );

        npcRosterView.Refresh(presentNpcs);
        

        eventDirector.ResolveCurrentSlotEvents(
            timeSystem.CurrentSlot,
            presentNpcs,
            worldState
            );

        eventPanelView.Refresh(
            eventDirector.CurrentMainEvent,
            eventDirector.CurrentSideEvent,
            npcManager
            );


        Debug.Log($"第 {timeSystem.CurrentDay} 天 / {timeSystem.GetCurrentSlotText()} / 剩余对话 {playerActionQuota.RemainingTalkCount}");

        if (eventDirector.CurrentMainEvent != null)
        {
            Debug.Log($"主事件：{eventDirector.CurrentMainEvent.Title}");
        }
        else
        {
            Debug.Log("主事件：未生成");
        }

        if (eventDirector.CurrentSideEvent != null)
        {
            Debug.Log($"次事件：{eventDirector.CurrentSideEvent.Title}");
        }
        else
        {
            Debug.Log("次事件：无");
        }
    }
    private void RefreshHud()
    {
        mainHudView.Refresh(
            timeSystem.CurrentDay,
            timeSystem.GetCurrentSlotText(),
            playerActionQuota.RemainingTalkCount
            );
    }
    public void RefreshHudOnly()
    {
        RefreshHud();
    }
    private void StartDay()
    {
        if (dailyLogSystem != null)
        {
            dailyLogSystem.StartNewDay();
        }

        playerActionQuota.ResetDailyQuota();
        schedulePlanner.BuildDailySchedules(npcManager.RuntimesStates,worldState,timeSystem.CurrentDay);
        RefreshState();
    }
}
