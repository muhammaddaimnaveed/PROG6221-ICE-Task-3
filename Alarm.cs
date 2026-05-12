using System;

public delegate void AlarmHandler();

public class Alarm
{
    public event AlarmHandler OnAlarmTriggered;

    public void TriggerAlarm()
    {
        Console.WriteLine("Alarm is triggered!");
        OnAlarmTriggered?.Invoke();
    }
}