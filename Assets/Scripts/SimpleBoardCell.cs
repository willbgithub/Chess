using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class SimpleBoardCell
{
    [SerializeField] ChessGame _parent;
    public ChessGame parent
    {
        get { return _parent; }
        set { _parent = value; }
    }
    [SerializeField] Vector2Int _coordinate;
    public Vector2Int coordinate
    {
        get { return _coordinate; }
        set
        {
            _coordinate = value;
        }
    }
    [SerializeField] ChessPieceObject _chessPieceObject;
    public ChessPieceObject chessPieceObject
    {
        get { return _chessPieceObject; }
        set
        {
            _chessPieceObject = value;
        }
    }
    [SerializeField] MoveData _assignedMove;
    public MoveData assignedMove
    {
        get { return _assignedMove; }
        set
        {
            _assignedMove = value;
            SetDot(!value.IsUnityNull());
        }
    }
}
