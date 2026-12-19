using UnityEngine;

public class Move
{
    // Constructor
    public Move(Vector2Int originCoordinate, Vector2Int targetCoordinate)
    {
        this.originCoordinate = originCoordinate;
        this.targetCoordinate = targetCoordinate;
    }

    // Functions
    public override string ToString()
    {
        return $"Move: {_originCoordinate} to {targetCoordinate}";
    }

    // Data
    [SerializeField] Vector2Int _originCoordinate;
    public Vector2Int originCoordinate
    {
        get { return _originCoordinate; }
        set { _originCoordinate = value; }
    }
    [SerializeField] Vector2Int _targetCoordinate;
    public Vector2Int targetCoordinate
    {
        get { return _targetCoordinate; }
        set { _targetCoordinate = value; }
    }
}
