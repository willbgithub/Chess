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

    // If target coordinate contains piece, leave it to Capture mode to determine if move is valid
    [SerializeField] bool _blockable;
    public bool blockable
    { get { return _blockable; } }

    // NO_CAPTURE           Move cannot capture pieces
    // CAPTURE              Move can capture pieces
    // EXCLUSIVE_CAPTURE    Move can only capture pieces
    [SerializeField] CAPTURE_MODE _captureMode;
    public CAPTURE_MODE captureMode
    { get { return _captureMode; } }

    [SerializeField] bool _firstMove;
    public bool firstMove
    { get { return _firstMove; } }

    // Move is repeatable until a condition has failed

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
