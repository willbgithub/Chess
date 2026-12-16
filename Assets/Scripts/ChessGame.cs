using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ChessGame : MonoBehaviour
{
    [SerializeField] Transform boardCellContainer;
    [SerializeField] TMP_Text turnLabel;

    [SerializeField] GameObject boardCellPrefab;
    [SerializeField] BoardCell[,] boardCells = new BoardCell[8,8];

    [SerializeField] ChessPiece pawnPrefab;
    [SerializeField] ChessPiece knightPrefab;
    [SerializeField] ChessPiece bishopPrefab;
    [SerializeField] ChessPiece rookPrefab;
    [SerializeField] ChessPiece queenPrefab;
    [SerializeField] ChessPiece kingPrefab;

    [SerializeField] GameObject chessPiecePrefab;

    // Data
    GameManager.TEAM activeTeam;
    ChessPieceObject selectedChessPieceObject;


    void SwapTurn()
    {
        if (activeTeam == GameManager.TEAM.WHITE)
        {
            SetTurn(GameManager.TEAM.BLACK);
        }
        else
        {
            SetTurn(GameManager.TEAM.WHITE);
        }
    }
    void SetTurn(GameManager.TEAM team)
    {
        activeTeam = team;
        if (team == GameManager.TEAM.WHITE)
        {
            turnLabel.text = "White's turn!";
        }
        else if (team == GameManager.TEAM.BLACK)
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
            if ((boardCell.chessPieceObject.team == activeTeam && selectedChessPieceObject.IsUnityNull()) || activeTeam == boardCell.chessPieceObject.team)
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
        OnMove(boardCell, selectedChessPieceObject);

    }
    void OnMove(BoardCell boardCell, ChessPieceObject chessPiece)
    {
        if (!boardCell.chessPieceObject.IsUnityNull())
        {
            OnCapture(boardCell.chessPieceObject);
        }
        chessPiece.transform.SetParent(boardCell.transform);
        chessPiece.transform.SetSiblingIndex(2);
        chessPiece.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
        chessPiece.boardCell = boardCell;
        chessPiece.moved = true;
        boardCell.chessPieceObject = chessPiece;

        SwapTurn();

        OnDeselect();
    }
    void OnCapture(ChessPieceObject chessPiece)
    {
        Destroy(chessPiece.gameObject);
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
                BoardCell cell = boardCells[column, row];
                cell.assignedMove = null;
            }
        }
    }
    void ShowLegalMoves(ChessPieceObject chessPieceObject)
    {
        int emergency = 200;

        List<Move> moves = chessPieceObject.chessPiece.moveset.moves;
        Vector2Int origin = chessPieceObject.boardCell.coordinate;
        for (int i = 0; i < moves.Count; i++)
        {
            Move move = moves[i];
            Debug.Log($"Move: {move}");
            bool repeat = true;
            Vector2Int targetCoordinate = move.targetCoordinate;
            Vector2Int clearCoordinate = move.clearCoordinate;
            if (chessPieceObject.team == GameManager.TEAM.BLACK)
            {
                targetCoordinate.y = -targetCoordinate.y;
                clearCoordinate.y = -clearCoordinate.y;
            }
            Vector2Int coordinate = origin + targetCoordinate;

            // Target coordinate is out of bounds!
            if (!IsValidCoordinate(coordinate))
            {
                Debug.Log("Target coordinate is out of bounds!");
                continue;
            }
            BoardCell boardCell = GetBoardCell(coordinate);

            // Clear coordinate is occupied!
            if ((clearCoordinate.x != 0 || clearCoordinate.y != 0) && GetBoardCell(clearCoordinate + origin).chessPieceObject != null)
            {
                Debug.Log("Clear coordinate is occupied!");
                continue;
            }
            
            while (repeat && emergency > 0)
            {
                emergency--;

                // Target space is occupied by friendly piece!
                if (boardCell.chessPieceObject != null && boardCell.chessPieceObject.team == chessPieceObject.team)
                {
                    Debug.Log("Target space is occupied by friendly piece!");
                    repeat = false;
                    continue;
                }

                // Target space is occupied and cannot be captured!
                if (boardCell.chessPieceObject != null && move.captureMode == Move.CAPTURE_MODE.NO_CAPTURE)
                {
                    Debug.Log("Target space is occupied and cannot be captured!");
                    repeat = false;
                    continue;
                }

                // Target space isn't occupied and is an exclusive capture!
                if (boardCell.chessPieceObject == null && move.captureMode == Move.CAPTURE_MODE.EXCLUSIVE_CAPTURE)
                {
                    Debug.Log("Target space isn't occupied and is an exclusive capture!");
                    repeat = false;
                    continue;
                }

                // Piece has moved already and the move disallows that!
                if (chessPieceObject.moved && move.firstMove)
                {
                    Debug.Log("Piece has already moved and the move disallows that!");
                    repeat = false;
                    continue;
                }

                if (boardCell.chessPieceObject != null && move.captureMode == Move.CAPTURE_MODE.CAPTURE)
                {
                    // Don't continue, just mark the next step as invalid
                    repeat = false;
                }

                boardCell.assignedMove = move;

                coordinate += targetCoordinate;
                // Target coordinate is out of bounds!
                if (!IsValidCoordinate(coordinate))
                {
                    Debug.Log("Target coordinate is out of bounds!");
                    repeat = false;
                    continue;
                }
                boardCell = GetBoardCell(coordinate);

                repeat = repeat && move.repeat;
            }
            if (emergency == 0)
            {
                Debug.LogError("ERROR: Infinite loop prevented!");
            }
        }
    }
    BoardCell GetBoardCell(Vector2Int position)
    {
        return boardCells[position.x, position.y];
    }
    bool IsValidCoordinate(Vector2Int position)
    {
        bool valid = position.x >= 0 && position.x < 8 && position.y >= 0 && position.y < 8;
        Debug.Log($"IsValidCoordinate({position}) -> {valid}");
        return valid;
    }
    void CreateBoard()
    {
        Debug.Log("ChessGame: CreateBoard()");

        // Create board cells
        for (int column = 0; column < 8; column++)
        {
            for (int row = 0; row < 8; row++)
            {
                Vector2Int coordinate = new(column, row);

                BoardCell boardCell = Instantiate(boardCellPrefab, boardCellContainer).GetComponent<BoardCell>();

                boardCells[column, row] = boardCell;


                boardCell.parent = this;
                boardCell.coordinate = coordinate;

                // White backrank
                if (row == 0)
                {
                    ChessPieceObject chessPiece = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                    chessPiece.transform.SetSiblingIndex(2);
                    if (column == 0 || column == 7)
                    {
                        chessPiece.Initialize(this, rookPrefab, GameManager.TEAM.WHITE, boardCell);
                    }
                    else if (column == 1 || column == 6)
                    {
                        chessPiece.Initialize(this, knightPrefab, GameManager.TEAM.WHITE, boardCell);
                    }
                    else if (column == 2 || column == 5)
                    {
                        chessPiece.Initialize(this, bishopPrefab, GameManager.TEAM.WHITE, boardCell);
                    }
                    else if (column == 3)
                    {
                        chessPiece.Initialize(this, queenPrefab, GameManager.TEAM.WHITE, boardCell);
                    }
                    else
                    {
                        chessPiece.Initialize(this, kingPrefab, GameManager.TEAM.WHITE, boardCell);
                    }
                }
                // White pawns
                else if (row == 1)
                {
                    ChessPieceObject pawn = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                    pawn.transform.SetSiblingIndex(2);
                    pawn.Initialize(this, pawnPrefab, GameManager.TEAM.WHITE, boardCell);
                }
                // Black pawns
                else if (row == 6)
                {
                    ChessPieceObject pawn = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                    pawn.transform.SetSiblingIndex(2);
                    pawn.Initialize(this, pawnPrefab, GameManager.TEAM.BLACK, boardCell);
                }
                // Black backrank
                else if (row == 7)
                {
                    ChessPieceObject chessPiece = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                    chessPiece.transform.SetSiblingIndex(2);
                    if (column == 0 || column == 7)
                    {
                        chessPiece.Initialize(this, rookPrefab, GameManager.TEAM.BLACK, boardCell);
                    }
                    else if (column == 1 || column == 6)
                    {
                        chessPiece.Initialize(this, knightPrefab, GameManager.TEAM.BLACK, boardCell);
                    }
                    else if (column == 2 || column == 5)
                    {
                        chessPiece.Initialize(this, bishopPrefab, GameManager.TEAM.BLACK, boardCell);
                    }
                    else if (column == 3)
                    {
                        chessPiece.Initialize(this, queenPrefab, GameManager.TEAM.BLACK, boardCell);
                    }
                    else
                    {
                        chessPiece.Initialize(this, kingPrefab, GameManager.TEAM.BLACK, boardCell);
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
        SetTurn(GameManager.TEAM.WHITE);
    }
    void Update()
    {
        
    }
}
