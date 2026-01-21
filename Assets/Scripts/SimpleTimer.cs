using System;
using UnityEngine;
using UnityEngine.Events;

public enum TimerType { None, Countdown, Stopwatch }

[Serializable]
public class TimerTime
{
    public int minutes;
    public float seconds;

    public TimerTime(int minutes, float seconds)
    {
        this.minutes = minutes;
        this.seconds = seconds;
    }
}

public class SimpleTimer
{
    private readonly TimerTime _startTime;
    private TimerTime _currentTime;
    private readonly TimerType _type;

    public bool countdownFinished = false;
    public UnityEvent countdownFinishedEvent;

    public SimpleTimer(TimerType type, int minutes, float seconds, UnityEvent countdownFinishedEvent = null)
    {
        _type = type;

        _startTime = new(minutes + Mathf.FloorToInt(seconds) / 60, seconds % 60);
        _currentTime = _startTime;

        this.countdownFinishedEvent = countdownFinishedEvent;
    }

    public void Update(float deltaTime)
    {
        Stopwatch(deltaTime);
        Countdown(deltaTime);
    }



    private void Stopwatch(float deltaTime)
    {
        if (_type != TimerType.Stopwatch) return;

        _currentTime.seconds += deltaTime;

        if (_currentTime.seconds >= 60)
        {
            _currentTime.minutes++;
            _currentTime.seconds = 0;
        }

    }


    private void Countdown(float deltaTime)
    {
        if (_type != TimerType.Countdown) return;

        if (countdownFinished) return;

        if (_currentTime.seconds <= 0)
        {
            if (_currentTime.minutes <= 0)
            {
                countdownFinishedEvent?.Invoke();
                return;
            }

            _currentTime.minutes--;
            _currentTime.seconds = 60;
        }

        _currentTime.seconds -= deltaTime;

    }


    public TimerTime ReadTime()
    {
        return _currentTime;
    }

    public string ReadTimeString()
    {
        return string.Format("{0:00}:{1:00}", _currentTime.minutes, _currentTime.seconds);
    }

    public void Reset()
    {
        _currentTime = _startTime;
    }
}
