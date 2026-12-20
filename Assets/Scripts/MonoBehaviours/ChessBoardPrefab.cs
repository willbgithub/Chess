using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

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

    public void OnChessBoardCellClick(ChessBoardCellPrefab chessBoardCell)
    {
        Debug.Log($"ChessBoardPrefab: OnChessBoardCellClick({chessBoardCell})");
        if (!chessBoardCell.assignedMove.IsUnityNull())
        {
            chessBoard.ExecuteMove(chessBoardCell.assignedMove);
            return;
        }
        if (!selectedPiece.IsUnityNull())
        {
            OnDeselect();
        }
        if (!chessBoardCell.chessPiece.IsUnityNull())
        {
            OnSelect(chessBoardCell.chessPiece);
        }
    }
    public void OnCapture(ChessPiece _chessPiece)
    {
        Destroy(_chessPiece.parent.gameObject);
    }
    public void OnExecuteMove(Move move)
    {
        Debug.Log($"ChessBoardPrefab: OnExecuteMove({move})");
        ChessBoardCellPrefab originCell = GetChessBoardCell(move.originCoordinate);
        ChessBoardCellPrefab targetCell = GetChessBoardCell(move.targetCoordinate);
        ChessPiecePrefab mover = move.mover.parent;
        originCell.chessPiece = null;
        targetCell.chessPiece = mover;
        OnDeselect();
    }
    public ChessBoardCellPrefab GetChessBoardCell(Vector2Int coordinate)
    {
        return chessBoardCells[coordinate.x, coordinate.y];
    }
    void OnDeselect()
    {
        Debug.Log($"ChessBoardPrefab: OnDeselect()");
        _selectedPiece = null;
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
        Debug.Log($"ChessBoardPrefab: OnSelect({chessPiece})");
        selectedPiece = chessPiece;
        List<Move> legalMoves = chessBoard.GetLegalMoves(chessPiece.chessPiece);
        for (int i = 0; i < legalMoves.Count; i++)
        {
            Move move = legalMoves[i];
            chessBoardCells[move.targetCoordinate.x, move.targetCoordinate.y].assignedMove = move;
        }
    }
    public void OnPlacePiece(ChessPiece _chessPiece)
    {
        ChessBoardCellPrefab chessBoardCell = chessBoardCells[_chessPiece.coordinate.x, _chessPiece.coordinate.y];
        ChessPiecePrefab chessPiece = Instantiate(chessPiecePrefab, chessBoardCell.transform);
        chessPiece.Initialize(_chessPiece);
        chessBoardCell.chessPiece = chessPiece;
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
    }
    void Awake()
    {
        Debug.Log("ChessBoardPrefab: Awake()");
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
