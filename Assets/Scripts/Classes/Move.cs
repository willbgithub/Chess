using UnityEngine;

public class Move
{
    // Constructor
    public Move(ChessPiece chessPiece, Vector2Int targetCoordinate)
    {
        this.chessPiece = chessPiece;
        this.targetCoordinate = targetCoordinate;
    }

    // Functions
    public override string ToString()
    {
        return $"Move: {chessPiece} to {targetCoordinate}";
    }

    // Data
    [SerializeField] ChessPiece _chessPiece;
    public ChessPiece chessPiece
    {
        get { return _chessPiece; }
        set { _chessPiece = value; }
    }
    [SerializeField] Vector2Int _targetCoordinate;
    public Vector2Int targetCoordinate
    {
        get { return _targetCoordinate; }
        set { _targetCoordinate = value; }
    }
}
