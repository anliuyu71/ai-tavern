using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TimeSlot
{
    Dawn,       //¡Ë≥ø
    Morning,    //‘Á…œ
    Noon,       //÷–ŒÁ
    Afternoon,  //œ¬ŒÁ
    Evening,    //ÕÌ…œ
    Midnight    //∞Î“π
}
public class TimeSystem : MonoBehaviour
{
    [SerializeField] private int currentDay = 1;
    [SerializeField] private TimeSlot currentSlot = TimeSlot.Dawn;
    public int CurrentDay => currentDay;
    public TimeSlot CurrentSlot => currentSlot;
    public void StartNewGame()
    {
        currentDay = 1;
        currentSlot = TimeSlot.Dawn;
    }
    public void AdvanceSlot()
    {
        if(currentSlot==TimeSlot.Midnight)
        {
            currentDay++;
            currentSlot = TimeSlot.Dawn;
            return;
        }
        currentSlot++;
    }
    public string GetCurrentSlotText()
    {
        switch(currentSlot)
        {
            case TimeSlot.Dawn:
                return "¡Ë≥ø";
            case TimeSlot.Morning:
                return "…œŒÁ";
            case TimeSlot.Noon:
                return "÷–ŒÁ";
            case TimeSlot.Afternoon:
                return "œ¬ŒÁ";
            case TimeSlot.Evening:
                return "ÕÌ…œ";
            case TimeSlot.Midnight:
                return "∞Î“π";
            default:
                return "";
        }
    }
}
