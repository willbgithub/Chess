using UnityEngine;

[CreateAssetMenu(fileName = "Move", menuName = "Scriptable Objects/Move")]
public class Move : ScriptableObject
{
    public enum CAPTURE_MODE { NO_CAPTURE, CAPTURE, EXCLUSIVE_CAPTURE };

    // Coordinate that the piece wants to move to
    [SerializeField] Vector2Int _targetCoordinate;
    public Vector2Int targetCoordinate
    { get { return _targetCoordinate; } }

    // Coordinate that must be clear in order to execute this move. If (0,0), ignore
    [SerializeField] Vector2Int _clearCoordinate;
    public Vector2Int clearCoordinate
    { get { return _clearCoordinate; } }

    // NO_CAPTURE           Move cannot capture pieces      (Pawn forward)
    // CAPTURE              Move can capture pieces
    // EXCLUSIVE_CAPTURE    Move can only capture pieces    (Pawn diagonal)
    [SerializeField] CAPTURE_MODE _captureMode;
    public CAPTURE_MODE captureMode
    { get { return _captureMode; } }

    // Whether the move can only be done as the piece's first move (Pawn forward 2 spaces)
    [SerializeField] bool _firstMove;
    public bool firstMove
    { get { return _firstMove; } }

    // Whether move is repeatable until another condition fails
    [SerializeField] bool _repeat;
    public bool repeat
    { get { return _repeat; } }

    [SerializeField] bool _castle;
    public bool castle
    { get { return _enPassant; } }

    [SerializeField] bool _enPassant;
    public bool enPassant
    { get { return _enPassant; } }
}
