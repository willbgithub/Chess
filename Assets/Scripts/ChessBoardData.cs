// ChessBoardData.cs
// Stores info about a chess board
// Piece placement, active player turn, individual piece info

using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static GameManager;

[Serializable]
public class ChessBoardData
{
    [SerializeField] BoardCell[,] boardCells;
    [SerializeField] TEAM _activeTeam;
    public TEAM activeTeam
    {
        get { return _activeTeam; }
        set { _activeTeam = value; }
    }
    [SerializeField] ChessGame _parent;
    public ChessGame parent
    {
        get { return _parent; }
        set { _parent = value; }
    }
    [SerializeField] ChessPiece kingPrefab;


    public ChessBoardData(ChessGame parent)
    {
        boardCells = new BoardCell[8, 8];
        this.parent = parent;
        kingPrefab = Resources.Load("ChessPiece/King") as ChessPiece;
        SetTurn(TEAM.WHITE);
    }
    public ChessBoardData(ChessBoardData chessBoardData)
    {
        boardCells = new BoardCell[8, 8];
        kingPrefab = Resources.Load("ChessPiece/King") as ChessPiece;
        for (int column = 0; column < 8; column++)
        {
            for (int row = 0; row < 8; row++)
            {
                boardCells[column, row] = chessBoardData.boardCells[column, row];
            }
        }
    }
    public void SetCoordinate(Vector2Int coordinate, ChessPieceObject chessPieceObject)
    {
        boardCells[coordinate.x, coordinate.y].chessPieceObject = chessPieceObject;
    }
    public void SetCoordinate(Vector2Int coordinate, BoardCell boardCell)
    {
        boardCells[coordinate.x, coordinate.y] = boardCell;
        boardCell.coordinate = coordinate;
    }
    public ChessBoardData AccessMove(ChessPieceObject chessPieceObject, MoveData move)
    {
        Debug.Log($"ChessBoardData: AccessMove({chessPieceObject}, {move})");
        ChessBoardData clone = new ChessBoardData(this);
        clone.ExecuteMove(chessPieceObject, move);
        Debug.Log($"ChessBoardData: AccessMove({chessPieceObject}, {move}) -> {clone}");
        return clone;
    }
    public void ExecuteMove(ChessPieceObject chessPieceObject, MoveData move)
    {
        //Debug.Log($"ChessBoardData: ExecuteMove({chessPieceObject}, {move})");
        BoardCell boardCell = move.targetCell;
        if (!boardCell.chessPieceObject.IsUnityNull())
        {
            OnCapture(boardCell.chessPieceObject);
        }
        chessPieceObject.boardCell = boardCell;
        chessPieceObject.moved = true;
        boardCell.chessPieceObject = chessPieceObject;
        if (!parent.IsUnityNull())
        {
            parent.OnMove(boardCell, chessPieceObject);
        }
        
        SwapTurn();
    }
    public void SwapTurn()
    {
        if (activeTeam == TEAM.WHITE)
        {
            SetTurn(TEAM.BLACK);
        }
        else
        {
            SetTurn(TEAM.WHITE);
        }
    }
    public void SetTurn(TEAM team)
    {
        if (!parent.IsUnityNull())
        {
            parent.OnSetTurn(team);
        }
        
        activeTeam = team;
    }
    public void OnCapture(ChessPieceObject chessPieceObject)
    {
        UnityEngine.Object.Destroy(chessPieceObject.gameObject);
    }
    public BoardCell GetBoardCell(Vector2Int position)
    {
        return boardCells[position.x, position.y];
    }
    public ChessPieceObject GetKing(TEAM team)
    {
        for (int column = 0; column < 8; column++)
        {
            for (int row = 0; row < 8; row++)
            {
                BoardCell boardCell = boardCells[column, row];
                ChessPieceObject chessPieceObject = boardCell.chessPieceObject;
                if (chessPieceObject.IsUnityNull() || chessPieceObject.team != team || chessPieceObject.chessPiece != kingPrefab)
                {
                    continue;
                }
                Debug.Log($"ChessBoardData: GetKing({team}) -> {chessPieceObject}");
                return chessPieceObject;
            }
        }
        Debug.LogError("ERROR: Could not find king!");
        return null;
    }
    public bool KingIsSafe()
    {
        // For every piece, check if it can capture the king
        ChessPieceObject king = GetKing(activeTeam);
        for (int column = 0; column < 8; column++)
        {
            for (int row = 0; row < 8; row++)
            {
                BoardCell boardCell = boardCells[column, row];
                ChessPieceObject chessPieceObject = boardCell.chessPieceObject;
                if (chessPieceObject.IsUnityNull() || chessPieceObject.team != activeTeam)
                {
                    continue;
                }
                List<ChessPieceObject> targets = GetTargets(chessPieceObject);
                if (targets.Contains(king))
                {
                    Debug.Log($"ChessBoardData: KingIsSafe() -> false");
                    return false;
                }
            }
        }
        Debug.Log($"ChessBoardData: KingIsSafe() -> true");
        return true;
    }

    // Returns list of legal moves that this piece can make
    public List<MoveData> GetLegalMoves(ChessPieceObject chessPieceObject)
    {
        //Debug.Log($"ChessBoardData: GetLegalMoves({chessPieceObject})");

        int emergency = 200;

        List<MoveData> legalMoves = new List<MoveData>();

        // For each move, if it's valid, add it to legalMoves
        List<Move> moves = chessPieceObject.chessPiece.moveset.moves;
        //Debug.Log($"Piece is a {chessPieceObject.chessPiece}, so it has {moves.Count} moves.");
        Vector2Int origin = chessPieceObject.boardCell.coordinate;
        //Debug.Log($"Origin is {origin}");

        for (int i = 0; i < moves.Count; i++)
        {
            Move move = moves[i];
            //Debug.Log($"Analyzing move {move}");

            Vector2Int clearCoordinate = move.clearCoordinate;
            Vector2Int targetCoordinate = move.targetCoordinate;
            if (chessPieceObject.team == TEAM.BLACK)
            {
                // Black has mirrored target coordinates
                targetCoordinate.y = -targetCoordinate.y;
                clearCoordinate.y = -clearCoordinate.y;
            }

            if ((clearCoordinate.x != 0 || clearCoordinate.y != 0) && GetBoardCell(clearCoordinate + origin).chessPieceObject != null)
            {
                // Invalid move: Clear coordinate is occupied!
                //Debug.Log("Clear coordinate is occupied!");
                continue;
            }
            if (chessPieceObject.moved && move.firstMove)
            {
                // Invalid move: Piece has moved already and the move disallows that!
                //Debug.Log("Piece has already moved and the move disallows that!");
                continue;
            }

            bool repeat = move.repeat;
            Vector2Int coordinate = origin + targetCoordinate;
            do
            {
                if (!IsValidCoordinate(coordinate))
                {
                    // Invalid move: Coordinate is out of bounds!
                    //Debug.Log("Coordinate is out of bounds!");
                    repeat = false;
                    continue;
                }

                ChessPieceObject targetPiece = GetBoardCell(coordinate).chessPieceObject;

                if (!targetPiece.IsUnityNull())
                {
                    if (targetPiece.team == chessPieceObject.team)
                    {
                        // Invalid move: Target space is occupied by friendly piece!
                        //Debug.Log("Target space is occupied by friendly piece!");
                        repeat = false;
                        continue;
                    }
                    else if (move.captureMode == Move.CAPTURE_MODE.NO_CAPTURE)
                    {
                        // Invalid move: Target space is occupied and cannot be captured!
                        //Debug.Log("Target space is occupied and cannot be captured!");
                        repeat = false;
                        continue;
                    }
                    else if (move.captureMode == Move.CAPTURE_MODE.CAPTURE)
                    {
                        // This move will capture a piece, so don't repeat it anymore
                        repeat = false;
                    }
                }
                else if (move.captureMode == Move.CAPTURE_MODE.EXCLUSIVE_CAPTURE)
                {
                    // Invalid move: Target space isn't occupied and is an exclusive capture!
                    //Debug.Log("Target space isn't occupied and is an exclusive capture!");
                    repeat = false;
                    continue;
                }
                MoveData moveData = new MoveData(GetBoardCell(origin), GetBoardCell(coordinate));
                // Add check for if it results in king danger
                if (!KeepsKingSafe(chessPieceObject, moveData))
                {
                    Debug.Log("Move would put king in danger!");
                    coordinate += targetCoordinate;
                    continue;
                }

                //Debug.Log("Legal move!");
                legalMoves.Add(moveData);

                coordinate += targetCoordinate;

                emergency--;

            } while (repeat && emergency > 0);
        }

        if (emergency <= 0)
        {
            Debug.LogError("Infinite loop prevented!");
        }

        Debug.Log($"ChessBoardData: GetLegalMoves({chessPieceObject}) -> {legalMoves}");

        return legalMoves;
    }

    // Returns list of other pieces that this piece can attack
    public List<ChessPieceObject> GetTargets(ChessPieceObject chessPieceObject)
    {
        //Debug.Log($"ChessBoardData: GetTargets({chessPieceObject})");

        int emergency = 200;

        List<ChessPieceObject> targets = new List<ChessPieceObject>();

        // For each move, if it's valid and it has a target, add the target
        List<Move> moves = chessPieceObject.chessPiece.moveset.moves;
        Vector2Int origin = chessPieceObject.boardCell.coordinate;
        for (int i = 0; i < moves.Count; i++)
        {
            Move move = moves[i];

            Vector2Int clearCoordinate = move.clearCoordinate;
            Vector2Int targetCoordinate = move.targetCoordinate;
            if (chessPieceObject.team == TEAM.BLACK)
            {
                // Black has mirrored target coordinates
                targetCoordinate.y = -targetCoordinate.y;
                clearCoordinate.y = -clearCoordinate.y;
            }

            if (move.captureMode == Move.CAPTURE_MODE.NO_CAPTURE)
            {
                // Irrelevant move: It cannot add a target
                //Debug.Log("Move cannot add a target!");
                continue;
            }
            if ((clearCoordinate.x != 0 || clearCoordinate.y != 0) && GetBoardCell(clearCoordinate + origin).chessPieceObject != null)
            {
                // Invalid move: Clear coordinate is occupied!
                //Debug.Log("Clear coordinate is occupied!");
                continue;
            }
            if (chessPieceObject.moved && move.firstMove)
            {
                // Invalid move: Piece has moved already and the move disallows that!
                //Debug.Log("Piece has already moved and the move disallows that!");
                continue;
            }

            bool repeat = move.repeat;
            Vector2Int coordinate = origin + targetCoordinate;

            do
            {
                if (IsValidCoordinate(coordinate))
                {
                    // Invalid move: Coordinate is out of bounds!
                    repeat = false;
                    continue;
                }

                ChessPieceObject targetPiece = GetBoardCell(coordinate).chessPieceObject;

                if (targetPiece.IsUnityNull())
                {
                    if (targetPiece.team == chessPieceObject.team)
                    {
                        // Invalid move: Target space is occupied by friendly piece!
                        //Debug.Log("Target space is occupied by friendly piece!");
                        repeat = false;
                        continue;
                    }
                    // This move will capture a piece, so don't repeat it anymore
                    targets.Add(targetPiece);
                    repeat = false;
                }
                else if (move.captureMode == Move.CAPTURE_MODE.EXCLUSIVE_CAPTURE)
                {
                    // Invalid move: Target space isn't occupied and is an exclusive capture!
                    //Debug.Log("Target space isn't occupied and is an exclusive capture!");
                    repeat = false;
                    continue;
                }

                emergency--;

            } while (repeat && emergency > 0);
        }
        Debug.Log($"ChessBoardData: GetTargets({chessPieceObject}) -> {targets}");
        return targets;
    }
    public bool KeepsKingSafe(ChessPieceObject chessPieceObject, MoveData move)
    {
        Debug.Log($"KeepsKingSafe({chessPieceObject}, {move})");
        ChessBoardData futureBoard = AccessMove(chessPieceObject, move);
        bool kingIsSafe = futureBoard.KingIsSafe();
        Debug.Log($"ChessBoardData: KeepsKingSafe({chessPieceObject}, {move}) -> {kingIsSafe}");
        return kingIsSafe;
    }
}
