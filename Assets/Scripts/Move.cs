using UnityEngine;

[CreateAssetMenu(fileName = "Move", menuName = "Scriptable Objects/Move")]
public class Move : ScriptableObject
{
    [SerializeField] bool _capture;
    public bool capture
    {
        get { return _capture; }
    }
}
