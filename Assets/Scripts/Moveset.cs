using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Moveset", menuName = "Scriptable Objects/Moveset")]
public class Moveset : ScriptableObject
{
    [SerializeField] List<Move> _moves;
    public List<Move> moves
    {
        get { return _moves; }
    }
}
