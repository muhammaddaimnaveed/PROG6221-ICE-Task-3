using System;
using System.Security.Claims;

class Example
{
    public static void RespondToAlarm()
    {
        Console.WriteLine("Warning! Take action immediately!");
    }

    static void Main()
    {
        Alarm alarm = new Alarm();

        alarm.OnAlarmTriggered += RespondToAlarm;

        alarm.TriggerAlarm();
    }
}