// A list of things that will happen when this move is completed.
// Basically the idea of "Rce8" except with more info; where the piece
// is moving from, what it captured, etc.

using UnityEngine;
using System;

[Serializable]
public class MoveData
{
    [SerializeField] BoardCell _originCell;
    public BoardCell originCell
    {
        get { return _originCell; }
        set { _originCell = value; }
    }
    [SerializeField] BoardCell _targetCell;
    public BoardCell targetCell
    {
        get { return _targetCell; }
        set { _targetCell = value; }
    }

    public MoveData(BoardCell originCell, BoardCell targetCell)
    {
        this.originCell = originCell;
        this.targetCell = targetCell;
    }
}
