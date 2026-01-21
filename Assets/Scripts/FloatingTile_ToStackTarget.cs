using UnityEngine;

public class FloatingTile_ToStackTarget : MonoBehaviour
{
    Collider2D _col2D;
    Rigidbody2D _rb2D;
    MiddleStackBase _middleStack;
    bool _canSwipe;
    float _velocity;
    Vector3 _direction;

    [Header("Settings")]
    [SerializeField] private float _requiredDistanceFromMiddleStack;
    [SerializeField] private float _angleToleranceToSideStackDirection;
    [SerializeField] private float _minVelocityToFlick;
    [SerializeField] private float _velocityMultiplier;
    [SerializeField] private bool _debug;

    StackTarget[] _stackTargets;





    private void Awake()
    {
        _col2D = GetComponent<Collider2D>();
        _rb2D = GetComponent<Rigidbody2D>();

        _middleStack = FindAnyObjectByType<MiddleStackBase>();
        _stackTargets = FindObjectsByType<StackTarget>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    public void OnTouch(Vector3 position)
    {
        if (_col2D.bounds.Contains(position))
        {
            _canSwipe = true;
            _rb2D.linearVelocity = Vector2.zero;
        }
        else _canSwipe = false;
    }

    public void OnSwipe(Vector3 position, Vector3 direction, float velocity)
    {
        if (!_canSwipe) return;
        _rb2D.position = position;
        _direction = direction;
        _velocity = velocity;

        Debug.DrawRay(transform.position, _direction * 100, Color.blue);
    }

    public void OnRelease(Vector3 position)
    {
        if (_debug) print($"<b>Relesed</b> -- direction: {_direction}, velocity: {_velocity}");

        _canSwipe = false;

        var sideStackDirection = ReturnVectorToStackWithinAngleTolerance(transform.position, _direction, _angleToleranceToSideStackDirection);
        var distanceFromMiddleStack = Vector3.Distance(transform.position, _middleStack.transform.position);

        if (sideStackDirection != Vector3.zero && distanceFromMiddleStack > _requiredDistanceFromMiddleStack && _velocity > _minVelocityToFlick)
        {
            _rb2D.AddForce(sideStackDirection.normalized * _velocity * _velocityMultiplier);
            Debug.DrawRay(transform.position, sideStackDirection, Color.red, 1f);
        }
        else
        {
            ResetFloatingTile(_middleStack.transform.position);
        }

    }


    public void ResetFloatingTile(Vector3 position)
    {
        _canSwipe = false;
        _rb2D.linearVelocity = Vector2.zero;
        _rb2D.position = position;
    }

    private Vector3 ReturnVectorToStackWithinAngleTolerance(Vector3 origin, Vector3 direction, float tolerance)
    {
        if (direction == Vector3.zero) return Vector3.zero;

        foreach (var sideStack in _stackTargets)
        {
            var vectorToSide = sideStack.transform.position - origin;
            var angle = Vector2.SignedAngle(vectorToSide, direction);
            if (_debug) print($"Origin: {origin}, input direction: {direction}, angle from side direction: {angle}.");
            if (Mathf.Abs(angle) < tolerance)
            {
                return vectorToSide;
            }
        }

        return Vector3.zero;
    }

}
