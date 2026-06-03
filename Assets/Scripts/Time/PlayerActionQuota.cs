using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerActionQuota : MonoBehaviour
{
    [SerializeField] private int maxTalkCountPerDay = 3;
    [SerializeField] private int remainingTalkCount;
    public int RemainingTalkCount => remainingTalkCount;
    public void ResetDailyQuota()
    {
        remainingTalkCount = maxTalkCountPerDay;
    }

    public bool CanTalk()
    {
        return remainingTalkCount > 0;
    }
    public bool ConsumeTalkQuota()
    {
        if(!CanTalk())
        {
            return false;
        }
        remainingTalkCount--;
        return true;
    }
}
