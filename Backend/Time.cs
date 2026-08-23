namespace Backend;

public class Time
{
    //Fields

    private int _hour;
    private int _minute;  
    private int _second;
    private int _millisecond;

    //Constructors
    public Time()
    {

    }
    public Time(int hour)
    {
        Hour = hour;

    }
    public Time(int hour, int minute)
    {
        Hour = hour;
        Minute = minute;

    }
    public Time(int hour, int minute, int second)
    {
        Hour = hour;
        Minute = minute;
        Second = second;
    }
    public Time(int hour, int minute, int second, int millisecond)
    {
        Hour = hour;
        Minute = minute;
        Second = second;
        Millisecond = millisecond;
    }

    //Propierties
    public int Hour
    {
        get => _hour;
        set => _hour = ValidHour(value);
    }
    public int Minute 
    { 
        get => _minute; 
        set => _minute = ValidMinute(value);
    }
    public int Second
    {
        get => _second;
        set => _second = ValidSecond(value);
    }
    public int Millisecond
    {
        get => _millisecond;
        set => _millisecond = ValidMillisecond(value);
    }

    //Public Methods
    public override string ToString()
    {
        int hourFormat = Hour;
        string period;

        if (Hour >= 13 && Hour <=23)
        {
            hourFormat = Hour - 12;
            period = "PM";
        }
        else if(Hour == 0)
        {
            hourFormat = 0;
            period = "AM";
        }
        else if( Hour >= 1 && Hour <= 11)
        {
            hourFormat = Hour;
            period = "AM";
        }
        else
        {
            hourFormat = 12;
            period = "PM";
        }
        return $"{hourFormat:D2}:{Minute:D2}:{Second:D2}.{Millisecond:D3} {period}";
    }

    public int ToMilliseconds()
    {
              
        int millisencodsToHours = Hour * 60 * 60 * 1000;
        int millisencodsToMinutes= Minute * 60 * 1000;
        int millisencodsToSecond = Second * 1000;
        int millisecondToMilliseconds = Millisecond;

        return millisencodsToHours + millisencodsToMinutes + millisencodsToSecond + millisecondToMilliseconds;

    }

    public int ToSeconds()
    {

        int secondsToHours = Hour * 60 * 60;
        int secondsToMinutes = Minute * 60;
        int secondsToSecond = Second;

        return secondsToHours + secondsToMinutes + secondsToSecond;

    }
    public int ToMinutes()
    {
        int minutesToHours = Hour * 60;
        int minutesToMinutes = Minute;

        return minutesToHours + minutesToMinutes;
    }

    public bool IsOtherDay(Time other)
    {
        int totalMilliseconds = this.ToMilliseconds() + other.ToMilliseconds();
        if(totalMilliseconds >= 86400000)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public Time Add(Time other)
    {
        int totalMilliseconds = this.Millisecond + other.Millisecond;
        int extraSecond = totalMilliseconds / 1000;
        int remainingMs = totalMilliseconds % 1000;

        int totalSeconds = this.Second + other.Second + extraSecond;
        int extraMinute = totalSeconds / 60;
        int remainingSeconds = totalSeconds % 60;

        int totalMinutes = this.Minute + other.Minute + extraMinute;
        int extraHour = totalMinutes / 60;
        int remainingMinutes = totalMinutes % 60;

        int totalHours = this.Hour + other.Hour + extraHour;
        int remainingHours = totalHours % 24;

        return new Time(remainingHours, remainingMinutes, remainingSeconds, remainingMs);

    }


    //Private Methods

    private int ValidHour(int hour)
    {
        if (hour < 0 || hour > 23)
        {
            throw new Exception($"The hour: {hour}, is not valid.");
        }        
        return hour;
    }
    private int ValidMinute(int minute)
    {
        if (minute < 0 || minute > 59)
        {
            throw new Exception($"The minute: {minute}, is not valid.");
        }
        return minute;
    }

    private int ValidSecond(int second)
    {
        if (second < 0 || second > 59)
        {
            throw new Exception($"The second: {second}, is not valid.");
        }
        return second;
    }

    private int ValidMillisecond(int millisecond)
    {
        if (millisecond < 0 || millisecond > 999)
        {
            throw new Exception($"The millisecond: {millisecond}, is not valid.");
        }
        return millisecond;
    }
}
