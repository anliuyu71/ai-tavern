using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLoopController : MonoBehaviour
{
    [SerializeField] private TimeSystem timeSystem;
    [SerializeField] private PlayerActionQuota playerActionQuota;
    [SerializeField]private MainHudView mainHudView;

    [SerializeField] private NpcManager npcManager;
    [SerializeField] private SchedulePlanner schedulePlanner;
    [SerializeField] private PresenceResolver presenceResolver;
    [SerializeField] private NpcRosterView npcRosterView;

    //将启动放到GameApp中
    //private void Start()
    //{
    //    StartNewGame();
    //}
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
            StartDay();
            return;
        }
        RefreshState();
    }
    //对UI进行更新
    private void RefreshState()
    {
        mainHudView.Refresh(
            timeSystem.CurrentDay,
            timeSystem.GetCurrentSlotText(),
            playerActionQuota.RemainingTalkCount
            );

        List<NpcRuntimeState> presentNpcs = presenceResolver.ResolvePresenceNpcs(
            timeSystem.CurrentSlot,
            npcManager.RuntimesStates
            );

        npcRosterView.Refresh(presentNpcs);
        Debug.Log($"第 {timeSystem.CurrentDay} 天 / {timeSystem.GetCurrentSlotText()} / 剩余对话 {playerActionQuota.RemainingTalkCount}");
    }
    private void StartDay()
    {
        playerActionQuota.ResetDailyQuota();
        schedulePlanner.BuildDailySchedules(npcManager.RuntimesStates);
        RefreshState();
    }
}
