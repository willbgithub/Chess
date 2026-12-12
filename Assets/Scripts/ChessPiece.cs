using UnityEngine;

[CreateAssetMenu(fileName = "ChessPiece", menuName = "Scriptable Objects/ChessPiece")]
public class ChessPiece : ScriptableObject
{
    [SerializeField] Moveset _moveset;
    public Moveset moveset
    {
        get { return _moveset; }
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
