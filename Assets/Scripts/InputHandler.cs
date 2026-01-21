using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class InputHandler : MonoBehaviour
{
    public static InputHandler Instance;

    private TrailRenderer _trailRenderer;

    [Header("Settings")]
    [SerializeField] private float holdDelay;
    [SerializeField] private float multiTapDelay;
    [Tooltip("Minimum distance that triggers a swipe action (in mm).")]
    [SerializeField] private float minSwipeDistance;

    [Header("Input Displays")]
    [SerializeField] private bool input;
    [SerializeField] private bool SustainedInput;
    [SerializeField] private bool singleTap;
    [SerializeField] private bool doubleTap;
    [SerializeField] private bool swipe;

    [Header("Events")]
    public UnityEvent<Vector3> TouchStart;
    public UnityEvent<Vector3> TouchHold;
    public UnityEvent<Vector3> TouchStop;
    public UnityEvent<Vector3> SingleTap;
    public UnityEvent<Vector3> DoubleTap;
    public UnityEvent<Vector3, Vector3, float> Swipe;

    [Header("Debug (don't change)")]
    public bool debug;
    [HideInInspector] public bool startTimer;
    [HideInInspector] public float timer;
    [HideInInspector] public TextMeshProUGUI fps;
    [HideInInspector] public Vector3 touchStartPosition;
    [HideInInspector] public Vector3 touchPreviousPosition;
    [HideInInspector] public Vector3 touchCurrentPosition;
    [HideInInspector] public Vector3 touchEndPosition;
    [HideInInspector] public float swipeVelocity;

    float _lastTimeStamp = 0;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        _trailRenderer = FindAnyObjectByType<TrailRenderer>(FindObjectsInactive.Include);
    }

    private void Update()
    {

#if UNITY_STANDALONE || UNITY_WEBPLAYER || UNITY_EDITOR

        if (Input.GetMouseButtonDown(0)) InputStart(Input.mousePosition);

        if (Input.GetMouseButtonUp(0)) InputEnd(Input.mousePosition);

        if (input) WhenReceivingInput(Input.mousePosition);


#elif UNITY_IOS || UNITY_ANDROID

        if (Input.touchCount > 0) 
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began) InputStart(touch.position);

            if (touch.phase == TouchPhase.Ended) InputEnd(touch.position);

            if (input) WhenReceivingInput(touch.position);
        }


#endif

        Timer();

        fps.text = $"FPS: {Mathf.Round(1f / Time.deltaTime)}";

        _trailRenderer.gameObject.SetActive(swipe);
    }




    private void InputStart(Vector3 position)
    {
        touchStartPosition = position;
        TouchStart.Invoke(touchStartPosition);
        if (debug) print($"Touch Start ({touchStartPosition}).");

        input = true;

        if (timer != 0 && timer < multiTapDelay)
        {
            doubleTap = true;
            DoubleTap.Invoke(touchStartPosition);
            if (debug) print($"Double Tap ({touchStartPosition}).");
        }

        else startTimer = true;
    }

    private void InputEnd(Vector3 position)
    {
        input = false;

        if (SustainedInput || doubleTap || singleTap || swipe)
        {
            SustainedInput = false;
            doubleTap = false;
            startTimer = false;
            swipe = false;
        }

        touchEndPosition = position;
        TouchStop.Invoke(touchEndPosition);
        if (debug) print($"Touch Stop ({touchEndPosition}).");
    }

    private void WhenReceivingInput(Vector3 position)
    {
        touchCurrentPosition = position;
        if (!swipe && (touchCurrentPosition - touchStartPosition).magnitude > minSwipeDistance * Screen.dpi / 25.4f)
        {
            swipe = true;
        }

        if (swipe)
        {
            var direction = touchCurrentPosition - touchPreviousPosition;
            _trailRenderer.transform.position = touchCurrentPosition;
            swipeVelocity = direction.magnitude / (Time.time - _lastTimeStamp);
            _lastTimeStamp = Time.time;
            Swipe.Invoke(touchCurrentPosition, direction.normalized, swipeVelocity);
            touchPreviousPosition = touchCurrentPosition;
        }

    }

    private void Timer()
    {
        if (startTimer) timer += Time.deltaTime;
        else timer = 0;

        if (timer > multiTapDelay && timer < holdDelay && !input)
        {
            startTimer = false;
            SingleTap.Invoke(touchStartPosition);
            if (debug) print($"Single Tap ({touchStartPosition}).");
        }

        if (timer > holdDelay && input && !swipe)
        {
            SustainedInput = true;
            TouchHold.Invoke(touchCurrentPosition);
            if (debug) print($"Touch Holding ({touchCurrentPosition}).");
        }
    }
}
