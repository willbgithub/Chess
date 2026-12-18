using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChessPieceObject : MonoBehaviour
{
    

    [SerializeField] ChessGame _parent;
    public ChessGame parent
    {
        get { return _parent; }
        set { _parent = value; }
    }

    [SerializeField] ChessPiece _chessPiece;
    public ChessPiece chessPiece
    {
        get { return _chessPiece; }
        set { _chessPiece = value; }
    }

    [SerializeField] GameManager.TEAM _team;
    public GameManager.TEAM team
    {
        get { return _team; }
        set { _team = value; }
    }

    [SerializeField] BoardCell _boardCell;
    public BoardCell boardCell
    {
        get { return _boardCell; }
        set 
        {
            if (!_boardCell.IsUnityNull())
            {
                _boardCell.chessPieceObject = null;
            }
            _boardCell = value;
        }
    }

    [SerializeField] bool _moved;
    public bool moved
    {
        get { return _moved; }
        set { _moved = value; }
    }

    [SerializeField] Image sprite;

    public ChessPieceObject(ChessPieceObject chessPieceObject)
    {
        parent = chessPieceObject.parent;
        chessPiece = chessPieceObject.chessPiece;
        team = chessPieceObject.team;
        boardCell = chessPieceObject.boardCell;
        moved = chessPieceObject.moved;
        sprite.sprite = chessPieceObject.sprite.sprite;
    }
    public void Initialize(ChessGame parent, ChessPiece chessPiece, GameManager.TEAM team, BoardCell boardCell)
    {
        //Debug.Log($"ChessPieceObject: Initialize({chessPiece}, {team}, {coordinate})");
        this.parent = parent;
        this.chessPiece = chessPiece;
        this.team = team;
        this.boardCell = boardCell;
        boardCell.chessPieceObject = this;
        moved = false;
        if (team == GameManager.TEAM.WHITE)
        {
            sprite.sprite = chessPiece.whiteSprite;
        }
        else
        {
            sprite.sprite = chessPiece.blackSprite;
        }
    }

    public override string ToString()
    {
        return chessPiece.pieceName;
    }

    void Awake()
    {
        //Debug.Log("ChessPieceObject: Awake()");
    }
    void Start()
    {
        //Debug.Log("ChessPieceObject: Start()");
    }
    void Update()
    {
        
    }
}
