using UnityEngine;
using System;
using static GameManager;

[Serializable]
public class ChessPiece
{
    // Constructor
    public ChessPiece(ChessPieceDefinition chessPieceDefinition, TEAM team)
    {
        //Debug.Log($"ChessPiece: Constructor({chessPieceDefinition}, {team})");
        this.chessPieceDefinition = chessPieceDefinition;
        this.team = team;
    }
    public ChessPiece(ChessPiece chessPiece)
    {
        Debug.Log($"ChessPiece: Copy Constructor({chessPiece})");
        chessPieceDefinition = chessPiece.chessPieceDefinition;
        Debug.Log($"chessPieceDefinition: {chessPieceDefinition}");
        team = chessPiece.team;
    }

    // Functions
    public override string ToString()
    {
        return $"{chessPieceDefinition.pieceName}";
    }

    // Member data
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
}
