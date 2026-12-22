using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static GameManager;

public class ChessBoardPrefab : MonoBehaviour
{
    [SerializeField] ChessBoard chessBoard;
    [SerializeField] Color lightSquareColor;
    [SerializeField] Color darkSquareColor;
    [SerializeField] ChessBoardCellPrefab chessBoardCellPrefab;
    [SerializeField] ChessBoardCellPrefab[,] _chessBoardCells;
    [SerializeField] ChessPiecePrefab chessPiecePrefab;

    [SerializeField] ChessPiecePrefab _selectedPiece;
    public ChessPiecePrefab selectedPiece
    {
        get { return _selectedPiece; }
        set { _selectedPiece = value; }
    }
    public ChessBoardCellPrefab[,] chessBoardCells
    {
        get { return _chessBoardCells; }
        set { _chessBoardCells = value; }
    }
    [SerializeField] ChessGame _parent;
    public ChessGame parent
    {
        get { return _parent; }
        set { _parent = value; }
    }

    [SerializeField] ChessPieceDefinition pawnDefinition;
    [SerializeField] ChessPieceDefinition knightDefinition;
    [SerializeField] ChessPieceDefinition bishopDefinition;
    [SerializeField] ChessPieceDefinition rookDefinition;
    [SerializeField] ChessPieceDefinition queenDefinition;
    [SerializeField] ChessPieceDefinition kingDefinition;


    
    public void OnChessBoardCellClick(ChessBoardCellPrefab chessBoardCell)
    {
        //Debug.Log($"ChessBoardPrefab: OnChessBoardCellClick({chessBoardCell})");
        if (chessBoard.gameOver)
        {
            return;
        }
        if (!chessBoardCell.assignedMove.IsUnityNull())
        {
            chessBoard.ExecuteMove(chessBoardCell.assignedMove);
            return;
        }
        if (selectedPiece == chessBoardCell.chessPiece)
        {
            OnDeselect();
            return;
        }
        if (!selectedPiece.IsUnityNull())
        {
            OnDeselect();
        }
        if (!chessBoardCell.chessPiece.IsUnityNull() && chessBoardCell.chessPiece.chessPiece.team == chessBoard.activeTeam)
        {
            OnSelect(chessBoardCell.chessPiece);
        }
    }
    public void OnPromotionPrompt()
    {
        Debug.Log($"ChessBoardPrefab: OnPromotionPrompt()");
        parent.OnPromotionPrompt(chessBoard.activeTeam);
    }
    public void OnPromote(ChessPieceDefinition promotion)
    {
        chessBoard.OnPromotion(promotion);
    }
    public void OnCapture(ChessPiece _chessPiece)
    {
        Destroy(_chessPiece.parent.gameObject);
    }
    public void OnExecuteMove(Move move)
    {
        //Debug.Log($"ChessBoardPrefab: OnExecuteMove({move})");
        if (move.moveDefinition.castle)
        {
            // Move king
            ChessBoardCellPrefab kingOriginCell = GetChessBoardCell(move.originCoordinate);
            ChessBoardCellPrefab newKingCell = GetChessBoardCell(move.targetCoordinate);
            ChessPiecePrefab king = move.mover.parent;
            kingOriginCell.chessPiece = null;
            newKingCell.chessPiece = king;

            // Move rook
            Vector2Int rookOrigin = new Vector2Int(7, move.originCoordinate.y);
            if (move.targetCoordinate.x == 2)
            {
                rookOrigin.x = 0;
            }
            ChessBoardCellPrefab rookOriginCell = GetChessBoardCell(rookOrigin);
            ChessBoardCellPrefab newRookCell = GetChessBoardCell(move.target.coordinate);
            ChessPiecePrefab rook = move.target.parent;
            rookOriginCell.chessPiece = null;
            newRookCell.chessPiece = rook;
        }
        else
        {
            ChessBoardCellPrefab originCell = GetChessBoardCell(move.originCoordinate);
            ChessBoardCellPrefab targetCell = GetChessBoardCell(move.targetCoordinate);
            ChessPiecePrefab mover = move.mover.parent;
            originCell.chessPiece = null;
            targetCell.chessPiece = mover;
            if (move.moveDefinition.enPassant)
            {
                ChessBoardCellPrefab capturedPawnCell = GetChessBoardCell(move.originCoordinate + move.moveDefinition.targetCoordinate);
                capturedPawnCell.chessPiece = null;
            }
        }
        OnDeselect();
    }
    
    public void OnUndoMove(Move move)
    {
        Debug.Log($"ChessBoardPrefab: OnUndoMove({move})");
        if (move.moveDefinition.castle)
        {

        }
        else
        {
            ChessBoardCellPrefab originCell = GetChessBoardCell(move.originCoordinate);
            ChessBoardCellPrefab targetCell = GetChessBoardCell(move.targetCoordinate);
            ChessPiecePrefab mover = move.mover.parent;
            originCell.chessPiece = mover;
            if (!move.target.IsUnityNull())
            {
                targetCell.chessPiece = move.target.parent;
            }
            else
            {
                targetCell.chessPiece = null;
            }

            if (move.moveDefinition.enPassant)
            {
                ChessBoardCellPrefab capturedPawnCell = GetChessBoardCell(move.originCoordinate + move.moveDefinition.targetCoordinate);
                capturedPawnCell.chessPiece = move.target.parent;
            }
        }
        OnDeselect();
    }
    public void UndoLastMove()
    {
        Debug.Log($"ChessBoardPrefab: UndoLastMove()");
        chessBoard.UndoLastMove();
    }
    public ChessBoardCellPrefab GetChessBoardCell(Vector2Int coordinate)
    {
        return chessBoardCells[coordinate.x, coordinate.y];
    }
    void OnDeselect()
    {
        //Debug.Log($"ChessBoardPrefab: OnDeselect()");
        if (!selectedPiece.IsUnityNull())
        {
            selectedPiece.SetSelected(false);
        }
        selectedPiece = null;
        for (int row = 0; row < 8; row++)
        {
            for (int column = 0; column < 8; column++)
            {
                chessBoardCells[column, row].assignedMove = null;
            }
        }
    }
    void OnSelect(ChessPiecePrefab chessPiece)
    {
        //Debug.Log($"ChessBoardPrefab: OnSelect({chessPiece})");
        selectedPiece = chessPiece;
        selectedPiece.SetSelected(true);
        List<Move> legalMoves = chessBoard.GetLegalMoves(chessPiece.chessPiece);
        for (int i = 0; i < legalMoves.Count; i++)
        {
            Move move = legalMoves[i];
            chessBoardCells[move.targetCoordinate.x, move.targetCoordinate.y].assignedMove = move;
        }
    }
    void Initialize()
    {
        Debug.Log("ChessBoardPrefab: Initialize()");

        chessBoardCells = new ChessBoardCellPrefab[8, 8];

        for (int row = 0; row < 8; row++)
        {
            for (int column = 0; column < 8; column++)
            {
                ChessBoardCellPrefab chessBoardCell = Instantiate(chessBoardCellPrefab, transform);
                chessBoardCells[column, row] = chessBoardCell;
                chessBoardCell.Initialize(this, column, row);
                if ((row + column) % 2 == 0)
                {
                    chessBoardCell.SetColors(darkSquareColor, lightSquareColor);
                }
                else
                {
                    chessBoardCell.SetColors(lightSquareColor, darkSquareColor);
                }
            }
        }

        chessBoard = new ChessBoard(this);

        SetUpBoard();
    }

    void SetUpBoard()
    {
        Debug.Log("ChessBoardPrefab: SetUpBoard()");

        for (int column = 0; column < 8; column++)
        {
            if (column == 0 || column == 7)
            {
                PlacePiece(new ChessPiece(rookDefinition, TEAM.WHITE, new Vector2Int(column, 0)));
                PlacePiece(new ChessPiece(rookDefinition, TEAM.BLACK, new Vector2Int(column, 7)));
            }
            else if (column == 1 || column == 6)
            {
                PlacePiece(new ChessPiece(knightDefinition, TEAM.WHITE, new Vector2Int(column, 0)));
                PlacePiece(new ChessPiece(knightDefinition, TEAM.BLACK, new Vector2Int(column, 7)));
            }
            else if (column == 2 || column == 5)
            {
                PlacePiece(new ChessPiece(bishopDefinition, TEAM.WHITE, new Vector2Int(column, 0)));
                PlacePiece(new ChessPiece(bishopDefinition, TEAM.BLACK, new Vector2Int(column, 7)));
            }
            PlacePiece(new ChessPiece(pawnDefinition, TEAM.WHITE, new Vector2Int(column, 1)));
            PlacePiece(new ChessPiece(pawnDefinition, TEAM.BLACK, new Vector2Int(column, 6)));
        }
        PlacePiece(new ChessPiece(queenDefinition, TEAM.WHITE, new Vector2Int(3, 0)));
        PlacePiece(new ChessPiece(queenDefinition, TEAM.BLACK, new Vector2Int(3, 7)));
        PlacePiece(new ChessPiece(kingDefinition, TEAM.WHITE, new Vector2Int(4, 0)));
        PlacePiece(new ChessPiece(kingDefinition, TEAM.BLACK, new Vector2Int(4, 7)));
    }
    public void PlacePiece(ChessPiece _chessPiece)
    {
        ChessBoardCellPrefab chessBoardCell = chessBoardCells[_chessPiece.coordinate.x, _chessPiece.coordinate.y];
        ChessPiecePrefab chessPiece = Instantiate(chessPiecePrefab, chessBoardCell.transform);
        chessPiece.Initialize(_chessPiece);
        chessBoardCell.chessPiece = chessPiece;
        if (_chessPiece.parent.IsUnityNull())
        {
            Debug.LogError("this is bad!");
        }
        chessBoard.PlacePiece(_chessPiece);
    }
    void Awake()
    {
        //Debug.Log("ChessBoardPrefab: Awake()");
    }
    void Start()
    {
        Debug.Log("ChessBoardPrefab: Start()");
        Initialize();
    }
    void Update()
    {
        
    }
}
