using UnityEngine;

[CreateAssetMenu(menuName = "Game Settings")]
public class SettingsScriptableObject : ScriptableObject
{
    public GameMode gameMode;
    public TimerType timerType;
    public int minutes;
    public int seconds;
    public int maxStrikes = 3;
}
