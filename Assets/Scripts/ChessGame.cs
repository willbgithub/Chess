using Mono.Cecil;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static GameManager;

public class ChessGame : MonoBehaviour
{
    [SerializeField] Transform boardCellContainer;
    [SerializeField] TMP_Text turnLabel;

    [SerializeField] ChessBoardData chessBoardData;

    [SerializeField] ChessPiece pawnPrefab;
    [SerializeField] ChessPiece knightPrefab;
    [SerializeField] ChessPiece bishopPrefab;
    [SerializeField] ChessPiece rookPrefab;
    [SerializeField] ChessPiece queenPrefab;
    [SerializeField] ChessPiece kingPrefab;

    [SerializeField] GameObject chessPiecePrefab;
    [SerializeField] GameObject boardCellPrefab;

    // Data
    ChessPieceObject selectedChessPieceObject;

    public void OnSetTurn(TEAM team)
    {
        if (team == TEAM.WHITE)
        {
            turnLabel.text = "White's turn!";
        }
        else
        {
            turnLabel.text = "Black's turn!";
        }
    }
    public void OnBoardCellPointerClick(BoardCell boardCell)
    {
        if (!boardCell.chessPieceObject.IsUnityNull())
        {
            // There is a chess piece on this cell
            if (boardCell.chessPieceObject == selectedChessPieceObject)
            {
                // Deselect the current piece
                OnDeselect();
                return;
            }
            if ((boardCell.chessPieceObject.team == chessBoardData.activeTeam && selectedChessPieceObject.IsUnityNull()) || chessBoardData.activeTeam == boardCell.chessPieceObject.team)
            {
                // Select piece
                OnSelect(boardCell.chessPieceObject);
                return;
            }
        }
        if (boardCell.assignedMove.IsUnityNull())
        {
            // No legal move
            return;
        }
        // Execute move
        chessBoardData.ExecuteMove(selectedChessPieceObject, boardCell.assignedMove);

    }
    public void OnMove(BoardCell boardCell, ChessPieceObject chessPieceObject)
    {
        chessPieceObject.transform.SetParent(boardCell.transform);
        chessPieceObject.transform.SetSiblingIndex(2);
        chessPieceObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);

        OnDeselect();
    }
    void OnCapture(ChessPieceObject chessPieceObject)
    {
        Destroy(chessPieceObject.gameObject);
    }
    void OnSelect(ChessPieceObject chessPieceObject)
    {
        OnDeselect();
        selectedChessPieceObject = chessPieceObject;
        ShowLegalMoves(chessPieceObject);
    }
    void OnDeselect()
    {
        selectedChessPieceObject = null;
        for (int column = 0; column < 8; column++)
        {
            for (int row = 0; row < 8; row++)
            {
                BoardCell cell = GetBoardCell(new Vector2Int(column, row));
                cell.assignedMove = null;
            }
        }
    }
    void ShowLegalMoves(ChessPieceObject chessPieceObject)
    {
        List<MoveData> moves = chessBoardData.GetLegalMoves(chessPieceObject);
        //Debug.Log($"ShowLegalMoves({chessPieceObject}) with {moves.Count} moves");
        for (int i = 0; i < moves.Count; i++)
        {
            MoveData move = moves[i];
            //Debug.Log($"Move: {move}");
            move.targetCell.assignedMove = move;
        }
    }
    BoardCell GetBoardCell(Vector2Int position)
    {
        return chessBoardData.GetBoardCell(position);
    }
    void CreateBoard()
    {
        Debug.Log("ChessGame: CreateBoard()");

        chessBoardData = new ChessBoardData(this);

        // Create board cells
        for (int column = 0; column < 8; column++)
        {
            for (int row = 0; row < 8; row++)
            {
                Vector2Int coordinate = new(column, row);

                BoardCell boardCell = Instantiate(boardCellPrefab, boardCellContainer).GetComponent<BoardCell>();
                chessBoardData.SetCoordinate(coordinate, boardCell);

                boardCell.parent = this;

                // White backrank
                if (row == 0)
                {
                    ChessPieceObject chessPiece = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                    chessPiece.transform.SetSiblingIndex(2);
                    if (column == 0 || column == 7)
                    {
                        chessPiece.Initialize(this, rookPrefab, TEAM.WHITE, boardCell);
                    }
                    else if (column == 1 || column == 6)
                    {
                        chessPiece.Initialize(this, knightPrefab, TEAM.WHITE, boardCell);
                    }
                    else if (column == 2 || column == 5)
                    {
                        chessPiece.Initialize(this, bishopPrefab, TEAM.WHITE, boardCell);
                    }
                    else if (column == 3)
                    {
                        chessPiece.Initialize(this, queenPrefab, TEAM.WHITE, boardCell);
                    }
                    else
                    {
                        chessPiece.Initialize(this, kingPrefab, TEAM.WHITE, boardCell);
                    }
                }
                // White pawns
                else if (row == 1)
                {
                    ChessPieceObject pawn = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                    pawn.transform.SetSiblingIndex(2);
                    pawn.Initialize(this, pawnPrefab, TEAM.WHITE, boardCell);
                }
                // Black pawns
                else if (row == 6)
                {
                    ChessPieceObject pawn = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                    pawn.transform.SetSiblingIndex(2);
                    pawn.Initialize(this, pawnPrefab, TEAM.BLACK, boardCell);
                }
                // Black backrank
                else if (row == 7)
                {
                    ChessPieceObject chessPiece = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                    chessPiece.transform.SetSiblingIndex(2);
                    if (column == 0 || column == 7)
                    {
                        chessPiece.Initialize(this, rookPrefab, TEAM.BLACK, boardCell);
                    }
                    else if (column == 1 || column == 6)
                    {
                        chessPiece.Initialize(this, knightPrefab, TEAM.BLACK, boardCell);
                    }
                    else if (column == 2 || column == 5)
                    {
                        chessPiece.Initialize(this, bishopPrefab, TEAM.BLACK, boardCell);
                    }
                    else if (column == 3)
                    {
                        chessPiece.Initialize(this, queenPrefab, TEAM.BLACK, boardCell);
                    }
                    else
                    {
                        chessPiece.Initialize(this, kingPrefab, TEAM.BLACK, boardCell);
                    }
                }
            }
        }
    }

    void Awake()
    {
        Debug.Log("ChessGame: Awake()");
    }
    void Start()
    {
        Debug.Log("ChessGame: Start()");
        CreateBoard();
    }
    void Update()
    {
        
    }
}
