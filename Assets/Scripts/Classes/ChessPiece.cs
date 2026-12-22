using UnityEngine;
using System;
using static GameManager;
using Unity.VisualScripting;
using System.Collections.Generic;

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
        moves = new List<Move>();
    }
    public ChessPiece(ChessPiece chessPiece)
    {
        //Debug.Log($"ChessPiece: Copy Constructor({chessPiece})");
        chessPieceDefinition = chessPiece.chessPieceDefinition;
        team = chessPiece.team;
        coordinate = chessPiece.coordinate;
        moves = new List<Move>();
        for (int i = 0; i < chessPiece.moves.Count; i++)
        {
            moves.Add(chessPiece.moves[i]);
        }
    }

    // Functions
    public void Promote(ChessPieceDefinition promotion)
    {
        chessPieceDefinition = promotion;
        if (!parent.IsUnityNull())
        {
            parent.OnPromotion();
        }
    }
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

    [SerializeReference] List<Move> _moves;
    public List<Move> moves
    {
        get { return _moves; }
        set { _moves = value; }
    }

    [SerializeField] Vector2Int _coordinate;
    public Vector2Int coordinate
    {
        get { return _coordinate; }
        set { _coordinate = value; }
    }
}
