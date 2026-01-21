using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using CandyCoded.HapticFeedback;
using UnityEngine.UI;
using System.Linq;


public enum GameMode { None, Endless, Limited }


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private ObservableProperty<int> score = new();
    private ObservableProperty<int> strikes = new();
    public int Score { get { return score.Value; } }

    public GameMode GameMode { get => gameMode; }

    private bool stopTime = false;

    [Header("References")] 
    [SerializeField] private TextMeshProUGUI versionText;
    [SerializeField] private TextMeshProUGUI fpsText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI touchPosText;
    [SerializeField] private TextMeshProUGUI touchDeltaText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private GameObject startOverlay;
    [SerializeField] private GameObject strikeContainer;
    [SerializeField] private GameObject strikePrefab;
    private SideStack[] _sideStacks;
    private SimpleTimer _timer;
    private AudioSource _audioSource;
    private bool _adWatched = false;
    private readonly List<float> _fpsCache = new();


    [Header("Settings")]
    [SerializeField] private int fpsCacheCapacity = 60;
    [SerializeField] private GameMode gameMode;

    [SerializeField] private TimerType timerType;
    [SerializeField] private int minutes;
    [SerializeField] private int seconds;
    [SerializeField] private int maxStrikes = 3;

    [Header("Events")]
    public UnityEvent countdownFinished;
    public UnityEvent endGame;

    [Header("Sounds")]
    [SerializeField] AudioClip strikeSound;
    [SerializeField] AudioClip scoreSound;
    [SerializeField] AudioClip selectGameModeSound;




    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);

        versionText.text = $"v{Application.version}";

        _sideStacks = FindObjectsByType<SideStack>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        _audioSource = GetComponent<AudioSource>();

        Application.targetFrameRate = 60;

        if (_sideStacks.Length > 0) UpdateScore(score.Value);

    }

    private void OnEnable()
    {
        score.OnChanged.AddListener(UpdateScore);
        strikes.OnChanged.AddListener(UpdateStrikes);
    }
    private void OnDisable()
    {
        score.OnChanged.RemoveListener(UpdateScore);
        strikes.OnChanged.RemoveListener(UpdateStrikes);
    }
    
    private void Update()
    {
        _fpsCache.Add(1f / Time.deltaTime);
        if (_fpsCache.Count > fpsCacheCapacity) _fpsCache.RemoveAt(0);
        fpsText.text = $"FPS: {_fpsCache.Average():N0}";
        
        if (stopTime) return;
        if (timerType == TimerType.None) return;
        _timer.Update(Time.deltaTime);
        timerText.text = _timer.ReadTimeString();
    }

    public void AddSettings(SettingsScriptableObject settings)
    {
        if (gameMode != GameMode.None) return;

        _audioSource.clip = selectGameModeSound;
        _audioSource.Play();

        gameMode = settings.gameMode;
        timerType = settings.timerType;
        minutes = settings.minutes;
        seconds = settings.seconds;
        maxStrikes = settings.maxStrikes;

        if (timerType != TimerType.None) _timer = new SimpleTimer(timerType, minutes, seconds, countdownFinished);

        //FIX LATER
        if (gameMode == GameMode.Limited)
        {
            FindAnyObjectByType<MiddleStackStart>(FindObjectsInactive.Include).gameObject.SetActive(false);
            FindAnyObjectByType<MiddleStackEndless>(FindObjectsInactive.Include).gameObject.SetActive(false);
            FindAnyObjectByType<MiddleStackLimted>(FindObjectsInactive.Include).gameObject.SetActive(true);
        }
        if (gameMode == GameMode.Endless)
        {
            FindAnyObjectByType<MiddleStackStart>(FindObjectsInactive.Include).gameObject.SetActive(false);
            FindAnyObjectByType<MiddleStackEndless>(FindObjectsInactive.Include).gameObject.SetActive(true);
            FindAnyObjectByType<MiddleStackLimted>(FindObjectsInactive.Include).gameObject.SetActive(false);
        }

        EnableAllSides();

        startOverlay.SetActive(false);

    }

    void UpdateScore(int value)
    {
        scoreText.text = value.ToString();

        if (value <= 0) return;

        _audioSource.clip = scoreSound;
        _audioSource.Play();

        scoreText.GetComponent<Animator>().SetTrigger("AddScore");
    }

    void UpdateStrikes(int value)
    {
        if (value == maxStrikes) endGame.Invoke();
    }

    void EnableAllSides() => _sideStacks.ToList().ForEach(x => x.stackEnabled = true);
    public void EndGame() => endGame.Invoke();
    public void StartTime() => stopTime = false;
    public void StopTime() => stopTime = true;
    public void SetGameOverText(string text) => gameOverText.text = text;
    public void SetTouchPosText(string text) => touchPosText.text = text;
    public void TouchDeltaText(string text) => touchDeltaText.text = text;

    public void AddPoint() => score.Value++;
    public void RemovePoint() => score.Value--;
    public void AddStrike()
    {
        HapticFeedback.HeavyFeedback();
        _audioSource.clip = strikeSound;
        _audioSource.Play();
        Instantiate(strikePrefab, strikeContainer.transform);
        strikes.Value++;
    }
    public void RemoveStrike()
    {
        Destroy(strikeContainer.transform.GetChild(0).gameObject);
        strikes.Value--;
    }
    public void LoadScene(int index) => SceneManager.LoadScene(index);
    public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    public void QuitGame() => Application.Quit();

    public void ContinueWithAdButton(Button button)
    {
        button.interactable = !_adWatched;
        _adWatched = true;
    }
}
