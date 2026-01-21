using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


public enum FloatingTileState
{
    Null,
    Stored,
    Waiting,
    Moving,
}

public class FloatingTile : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    private static int _id; 
    public int id;
    
    private Collider2D _col2D;
    private Rigidbody2D _rb2D;
    private AudioSource _audioSource;
    private ObjectScaler _scaler;
    private MiddleStackBase _middleStack;

    public FloatingTileState State { get; private set; }
    public ObservableProperty<bool> Collisions { get; set; } = new();
    public UnityEvent<Tile, FloatingTile> LiftEvent { get; set; } = new();
    public UnityEvent<Tile, FloatingTile> ReleaseEvent { get; set; } = new();
    [CanBeNull] public Tile Cargo { get; set; }

    private Vector2 _touchPosition;
    private Vector2 _touchDistanceFromCenter;
    private readonly List<Vector2> _touchDeltaBuffer = new();
    [SerializeField] private int touchDeltaBufferSize = 30;
    private static int _liftID;

    private InputSystem_Actions _inputSystemActions;

    [SerializeField] private bool interactable = true;
    private bool _enableDrag;
    private bool _checkVelocity;

    #region Setup
    private void OnEnable()
    {
        Collisions.OnChanged.AddListener(ToggleCollision);
        
        _inputSystemActions.Player.Touch.canceled += OnTouch;
        _inputSystemActions.Player.Drag.performed += OnDrag;
        _inputSystemActions.Player.Position.performed += OnPosition;
        
        _inputSystemActions.Player.Enable();
    }

    private void OnDisable()
    {
        Collisions.OnChanged.RemoveListener(ToggleCollision);
        
        _inputSystemActions.Player.Touch.canceled -= OnTouch;
        _inputSystemActions.Player.Drag.performed -= OnDrag;
        _inputSystemActions.Player.Position.performed -= OnPosition;
        
        _inputSystemActions.Player.Disable();
    }

    private void OnDestroy()
    {
        _inputSystemActions.Dispose();
    }

    public void Initialize (MiddleStackBase middleStack)
    {
        _middleStack = middleStack;
        id = _id++;
        name = "FloatingTile" + id;
        _enableDrag = false;
    }
    
    private void Awake()
    {
        _col2D = GetComponent<Collider2D>();
        _rb2D = GetComponent<Rigidbody2D>();
        _audioSource = GetComponent<AudioSource>();
        _scaler = GetComponent<ObjectScaler>();
        
        _inputSystemActions = new InputSystem_Actions();
        _inputSystemActions.Player.AddCallbacks(this);
    }
    
    #endregion
    
    private void FixedUpdate()
    {
        if (!_checkVelocity) return;
        if (_rb2D.linearVelocity.sqrMagnitude < 64f)
        {
            _middleStack.ResetFloatingTile(this);
        }
    }

    public void OnTouch(InputAction.CallbackContext context)
    {
        if (!interactable) return;
        if (!_enableDrag) return;
        if (_liftID != id) return;
        if (context.phase != InputActionPhase.Canceled) return;
        
        ReleaseEvent.Invoke(Cargo, this);

        float x = 0;
        float y = 0;

        _touchDeltaBuffer.ForEach(
            delta =>
            {
                x += delta.x;
                y += delta.y;
            });

        if (_touchDeltaBuffer.Count != 0)
        {
            var averageDelta = new Vector2(x / _touchDeltaBuffer.Count, y / _touchDeltaBuffer.Count);
            _touchDeltaBuffer.Clear();

            MoveTile(averageDelta * Application.targetFrameRate);
        }
        else MoveTile(Vector2.zero);

        _enableDrag = false;
    }

    public void OnDrag(InputAction.CallbackContext context)
    {
        //Change position of floating tile to drag position
        if (!interactable) return;
        if (!_enableDrag) return;
        if (_liftID != id) return;

        var touchDelta = context.ReadValue<Vector2>();
        GameManager.Instance.TouchDeltaText(touchDelta.ToString());

        _rb2D.position = _touchPosition + _touchDistanceFromCenter;

        _touchDeltaBuffer.Add(touchDelta);

        if (_touchDeltaBuffer.Count > touchDeltaBufferSize) _touchDeltaBuffer.RemoveAt(0);
    }

    public void OnPosition(InputAction.CallbackContext context)
    {
        if (!interactable) return;

        _touchPosition = context.ReadValue<Vector2>();
        GameManager.Instance.SetTouchPosText(_touchPosition.ToString());

        if (_enableDrag) return;
        if (_col2D.bounds.Contains(_touchPosition))
        {
            print($"<color=yellow>{name} got grabbed.</color>");
            _liftID = id;
            _enableDrag = true;
            State = FloatingTileState.Moving;
            _touchDistanceFromCenter = new Vector2(transform.position.x, transform.position.y) - _touchPosition;
            _rb2D.linearVelocity = Vector2.zero;
            LiftEvent.Invoke(GetComponentInChildren<Tile>(), this);
            _audioSource.Play();
        }
    }

    private void MoveTile(Vector2 direction)
    {
        print($"Move {name} in direction: {direction}");
        
        if (direction != Vector2.zero) _rb2D.AddForce(direction, ForceMode2D.Impulse);

        _checkVelocity = true;
    }


    public void ResetFloatingTile(Vector3 position, FloatingTileState state, string debugMessage = null)
    {
        State = state;
        _enableDrag = false;
        _checkVelocity = false;
        _rb2D.linearVelocity = Vector2.zero;
        _scaler.ResetScale(true);
        transform.position = position;
        transform.rotation = Quaternion.identity;
        if (debugMessage != null)
        {
            debugMessage += $" {name} position: {transform.position}.";
            print(debugMessage);
        }
    }

    private void ToggleCollision(bool enable)
    {
        print($"Toggle collision on {name} in direction: {enable}");
        interactable = enable;
        _col2D.enabled = enable;
        _rb2D.simulated = enable;
    }
}