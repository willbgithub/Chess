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
    [SerializeField] Transform chessBoardCellContainer;
    [SerializeField] Transform animatingPiecesContainer;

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

    public void OnCastle()
    {
        if (parent.IsUnityNull())
        {
            return;
        }
        parent.OnCastle();
    }
    public void OnGameEnd()
    {
        if (parent.IsUnityNull())
        {
            return;
        }
        parent.OnGameEnd();
    }
    public void OnMoveCheck()
    {
        if (parent.IsUnityNull())
        {
            return;
        }
        parent.OnMoveCheck();
    }
    public void OnMove(TEAM team)
    {
        if (parent.IsUnityNull())
        {
            return;
        }
        parent.OnMove(team);
    }
    public void OnPromote()
    {
        if (parent.IsUnityNull())
        {
            return;
        }
        parent.OnPromote();
    }

    void OnPieceAnimationStart(ChessPiecePrefab chessPiece, Vector2 startPosition, Vector2 endPosition)
    {
        //Debug.Log($"ChessBoardPrefab: OnPieceAnimationStart({chessPiece})");
        chessPiece.transform.SetParent(animatingPiecesContainer);
        chessPiece.StartAnimation(startPosition, endPosition);
    }
    public void OnPieceAnimationEnd(ChessPiecePrefab chessPiece)
    {
        //Debug.Log($"ChessBoardPrefab: OnPieceAnimationEnd({chessPiece})");
        chessPiece.transform.SetParent(GetChessBoardCell(chessPiece.chessPiece.coordinate).transform);
        chessPiece.transform.SetAsFirstSibling();
    }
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
        //Debug.Log($"ChessBoardPrefab: OnPromotionPrompt()");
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
    public void PlayCaptureNoise()
    {
        parent.OnCapture();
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

            OnPieceAnimationStart(king, kingOriginCell.transform.position, newKingCell.transform.position);
            OnPieceAnimationStart(rook, rookOriginCell.transform.position, newRookCell.transform.position);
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
            OnPieceAnimationStart(mover, originCell.transform.position, targetCell.transform.position);
        }
        OnDeselect();
    }
    
    public void OnUndoMove(Move move)
    {
        Debug.Log($"ChessBoardPrefab: OnUndoMove({move})");
        if (move.moveDefinition.castle)
        {
            // Move king
            ChessBoardCellPrefab kingOriginCell = GetChessBoardCell(move.originCoordinate);
            ChessBoardCellPrefab newKingCell = GetChessBoardCell(move.targetCoordinate);
            ChessPiecePrefab king = move.mover.parent;
            newKingCell.chessPiece = null;
            kingOriginCell.chessPiece = king;
            
            // Move rook
            ChessBoardCellPrefab rookOriginCell = GetChessBoardCell(move.target.coordinate);
            Vector2Int rookPostCastleCoordinate = new Vector2Int(5, 0);
            if (move.moveDefinition.targetCoordinate.x < 0)
            {
                rookPostCastleCoordinate.x = 3;
            }
            if (move.mover.team == TEAM.BLACK)
            {
                rookPostCastleCoordinate.y = 7;
            }
            ChessBoardCellPrefab newRookCell = GetChessBoardCell(rookPostCastleCoordinate);
            ChessPiecePrefab rook = move.target.parent;
            newRookCell.chessPiece = null;
            rookOriginCell.chessPiece = rook;

            OnPieceAnimationStart(king, newKingCell.transform.position, kingOriginCell.transform.position);
            OnPieceAnimationStart(rook, newRookCell.transform.position, rookOriginCell.transform.position);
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
            OnPieceAnimationStart(mover, targetCell.transform.position, originCell.transform.position);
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
                ChessBoardCellPrefab chessBoardCell = Instantiate(chessBoardCellPrefab, chessBoardCellContainer);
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
        chessPiece.Initialize(this, _chessPiece);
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
