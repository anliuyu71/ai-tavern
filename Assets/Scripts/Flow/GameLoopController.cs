using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLoopController : MonoBehaviour
{
    [SerializeField] private TimeSystem timeSystem;
    [SerializeField] private PlayerActionQuota playerActionQuota;
    [SerializeField]private MainHudView mainHudView;

    //将启动放到GameApp中
    //private void Start()
    //{
    //    StartNewGame();
    //}
    public void StartNewGame()
    {
        timeSystem.StartNewGame();
        playerActionQuota.ResetDailyQuota();
        RefreshState();
    }
    //推进下一个时间段，可能是同一天的下一个时间段，也可能是下一天的第一个时间段
    public void AdvanceTimeSlot()
    {
        int previousDay = timeSystem.CurrentDay;
        timeSystem.AdvanceSlot();
        if(timeSystem.CurrentDay != previousDay)
        {
            playerActionQuota.ResetDailyQuota();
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
        Debug.Log($"第 {timeSystem.CurrentDay} 天 / {timeSystem.GetCurrentSlotText()} / 剩余对话 {playerActionQuota.RemainingTalkCount}");
    }
}
