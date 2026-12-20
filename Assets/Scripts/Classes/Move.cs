using UnityEngine;
using System;
using Unity.VisualScripting;
[Serializable]
public class Move
{
    // Constructor
    public Move(ChessPiece mover, ChessPiece target, Vector2Int originCoordinate, Vector2Int targetCoordinate)
    {
        this.mover = mover;
        this.target = target;
        this.originCoordinate = originCoordinate;
        this.targetCoordinate = targetCoordinate;
    }
    public Move(Move move)
    {
        mover = new ChessPiece(move.mover);
        if (!move.target.IsUnityNull())
        {
            target = new ChessPiece(move.target);
        }
        originCoordinate = move.originCoordinate;
        targetCoordinate = move.targetCoordinate;
    }


    // Functions
    public override string ToString()
    {
        return $"Move: {_originCoordinate} to {targetCoordinate}";
    }

    // Data
    [SerializeField] ChessPiece _mover;
    public ChessPiece mover
    {
        get { return _mover; }
        set { _mover = value; }
    }
    [SerializeField] ChessPiece _target;
    public ChessPiece target
    {
        get { return _target; }
        set { _target = value; }
    }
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
