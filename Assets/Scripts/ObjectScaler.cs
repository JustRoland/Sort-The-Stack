using UnityEngine;

[ExecuteInEditMode]
public class ObjectScaler : MonoBehaviour
{
    public bool lockScale;
    [SerializeField] private Vector3 _baseScale;
    [SerializeField] private float _multiplier;
    private MiddleStackBase _middleStack;
    private float _distance;

    private void Awake()
    {
        _middleStack = FindAnyObjectByType<MiddleStackBase>();
    }

    private void Update()
    {
        if (lockScale) return;

        _distance = _middleStack.transform.position.y - transform.position.y;

        transform.localScale = _baseScale + Vector3.one * _distance * _multiplier;
    }

    public void ResetScale(bool @lock)
    {
        transform.localScale = _baseScale;
        lockScale = @lock;
    }
}
