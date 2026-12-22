using System.Collections.Generic;
using UnityEngine;
using static GameManager;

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

    [SerializeField] List<TAG> _tags;
    public List<TAG> tags
    {
        get { return _tags; }
        set { _tags = value; }
    }
}
