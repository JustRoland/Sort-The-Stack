using UnityEngine;

public class StackTarget : MonoBehaviour
{

    public SideStack SideStack { get; private set; }

    public void SetSide(SideStack sideStack)
    {
        SideStack = sideStack;
    }
}
