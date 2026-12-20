using UnityEngine;
using System;
using static GameManager;
using Unity.VisualScripting;

[Serializable]
public class ChessPiece
{
    // Constructor
    public ChessPiece(ChessPieceDefinition chessPieceDefinition, TEAM team, Vector2Int coordinate)
    {
        //Debug.Log($"ChessPiece: Constructor({chessPieceDefinition}, {team})");
        this.chessPieceDefinition = chessPieceDefinition;
        this.team = team;
        this.coordinate = coordinate;
    }
    public ChessPiece(ChessPiece chessPiece)
    {
        //Debug.Log($"ChessPiece: Copy Constructor({chessPiece})");
        chessPieceDefinition = chessPiece.chessPieceDefinition;
        team = chessPiece.team;
        coordinate = chessPiece.coordinate;
    }

    // Functions
    public override string ToString()
    {
        return $"{chessPieceDefinition.pieceName}";
    }

    // Member data
    [SerializeField] ChessPiecePrefab _parent;
    public ChessPiecePrefab parent
    {
        get { return _parent; }
        set { _parent = value; }
    }

    [SerializeField] ChessPieceDefinition _chessPieceDefinition;
    public ChessPieceDefinition chessPieceDefinition
    {
        get { return _chessPieceDefinition; }
        set { _chessPieceDefinition = value; }
    }
    
    [SerializeField] TEAM _team;
    public TEAM team
    {
        get { return _team; }
        set { _team = value; }
    }

    [SerializeField] bool _moved;
    public bool moved
    {
        get { return _moved; }
        set { _moved = value; }
    }

    [SerializeField] Vector2Int _coordinate;
    public Vector2Int coordinate
    {
        get { return _coordinate; }
        set { _coordinate = value; }
    }
}
