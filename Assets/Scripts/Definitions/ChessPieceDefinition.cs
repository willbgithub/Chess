using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ChessPieceDefinition", menuName = "Scriptable Objects/ChessPieceDefinition")]
public class ChessPieceDefinition : ScriptableObject
{
    [SerializeField] List<MoveDefinition> _moveDefinitions;
    public List<MoveDefinition> moveDefinitions
    {
        get { return _moveDefinitions; }
    }

    [SerializeField] Sprite _whiteSprite;
    public Sprite whiteSprite
    {
        get { return _whiteSprite; }
    }

    [SerializeField] Sprite _blackSprite;
    public Sprite blackSprite
    {
        get { return _blackSprite; }
    }

    [SerializeField] string _pieceName;
    public string pieceName
    {
        get { return _pieceName; }
    }
}
