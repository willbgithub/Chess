using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System;
using static GameManager;
using static UnityEngine.UI.Image;
[Serializable]
public class ChessBoard
{

    // Constructor
    public ChessBoard(ChessBoardPrefab parent)
    {
        Debug.Log("ChessBoard: Constructor");
        this.parent = parent;
        board = new ChessPiece[8, 8];
    }
    public ChessBoard(ChessBoard chessBoard)
    {
        //Debug.Log("ChessBoard: Copy Constructor");
        board = new ChessPiece[8, 8];
        for (int row = 0; row < 8; row++)
        {
            for (int column = 0; column < 8; column++)
            {
                ChessPiece chessPiece = chessBoard.board[column, row];
                if (chessPiece.IsUnityNull())
                {
                    continue;
                }
                board[column, row] = new ChessPiece(chessPiece);
            }
        }
    }

    // Functions
    // Returns whether the move keeps the mover's king safe or not
    public bool KeepsKingSafe(Move move)
    {
        ChessBoard clone = new ChessBoard(this);
        clone.ExecuteMoveShallow(new Move(move));
        bool safe = clone.KingIsSafe(move.mover.team);
        //Debug.Log($"ChessBoard: KeepsKingSafe({move}) -> {safe}");
        return safe;
    }
    // Returns safety of king
    public bool KingIsSafe(TEAM team)
    {
        bool safe = !CellIsTargeted(GetKing(team), team);
        Debug.Log($"ChessBoard: KingIsSafe({team}) -> {safe}");
        return safe;
    }
    // Returns position of king
    public Vector2Int GetKing(TEAM team)
    {
        for (int row = 0; row < 8; row++)
        {
            for (int column = 0; column < 8; column++)
            {
                ChessPiece piece = board[column, row];
                if (piece.IsUnityNull() || piece.team != team || piece.chessPieceDefinition != Resources.Load("ChessPieceDefinitions/KingDefinition"))
                {
                    continue;
                }
                Vector2Int value = new Vector2Int(column, row);
                //Debug.Log($"GetKing({team}) -> {value}");
                return value;
            }
        }
        Debug.LogError("ERROR: Could not find king!");
        return new Vector2Int(-1, -1);
    }

    // Execute a move without checking for checkmate/stalemate. Used for clone boards that exist to test one move
    void ExecuteMoveShallow(Move move)
    {
        //Debug.Log($"ChessBoard: ExecuteMove({move})");
        Vector2Int coordinate = move.originCoordinate;
        board[coordinate.x, coordinate.y] = null;
        if (!move.target.IsUnityNull())
        {
            OnCapture(move.target);
        }
        board[move.targetCoordinate.x, move.targetCoordinate.y] = move.mover;
        move.mover.coordinate = move.targetCoordinate;
        move.mover.moved = true;

        SwapTurn();
    }
    public void ExecuteMove(Move move)
    {
        //Debug.Log($"ChessBoard: ExecuteMove({move})");
        Vector2Int coordinate = move.originCoordinate;
        board[coordinate.x, coordinate.y] = null;
        if (!move.target.IsUnityNull())
        {
            OnCapture(move.target);
        }
        board[move.targetCoordinate.x, move.targetCoordinate.y] = move.mover;
        move.mover.coordinate = move.targetCoordinate;
        move.mover.moved = true;
        
        if (!parent.IsUnityNull())
        {
            parent.OnExecuteMove(move);
        }

        SwapTurn();

        if (!HasLegalMoves(activeTeam))
        {
            if (KingIsSafe(activeTeam))
            {
                OnStalemate();
                return;
            }
            OnCheckmated(activeTeam);
            return;
        }
    }
    bool HasLegalMoves(TEAM team)
    {
        for (int row = 0; row < 8; row++)
        {
            for (int column = 0; column < 8; column++)
            {
                ChessPiece chessPiece = board[column, row];
                if (chessPiece.IsUnityNull() || chessPiece.team != team || GetLegalMoves(chessPiece).Count == 0)
                {
                    continue;
                }
                Debug.Log($"ChessBoard: HasLegalMoves({team}) -> true");
                return true;
            }
        }
        Debug.Log($"ChessBoard: HasLegalMoves({team}) -> false");
        return false;
    }
    void OnCheckmated(TEAM team)
    {
        Debug.Log($"ChessBoard: OnCheckmated({team})");
        gameOver = true;
    }
    void OnStalemate()
    {
        Debug.Log($"ChessBoard: OnStalemate()");
        gameOver = true;
    }
    void OnCapture(ChessPiece chessPiece)
    {
        //Debug.Log($"OnCapture({chessPiece})");
        if (!parent.IsUnityNull())
        {
            parent.OnCapture(chessPiece);
        }
    }
    // Returns whether the cell is targeted by an enemy piece
    public bool CellIsTargeted(Vector2Int observedCoordinate, TEAM victim)
    {
        if (!IsValidCoordinate(observedCoordinate))
        {
            return false;
        }
        int emergency = 200;
        for (int row = 0; row < 8; row++)
        {
            for (int column = 0; column < 8; column++)
            {
                ChessPiece chessPiece = board[column, row];
                if (chessPiece.IsUnityNull() || chessPiece.team == victim)
                {
                    continue;
                }
                // This is an enemy piece
                // For each move it has, check if it targets the coordinate cell and is an attack, and is legal
                Vector2Int origin = new Vector2Int(column, row);
                for (int i = 0; i < chessPiece.chessPieceDefinition.moveDefinitions.Count; i++)
                {
                    MoveDefinition moveDefinition = chessPiece.chessPieceDefinition.moveDefinitions[i];

                    Vector2Int clearCoordinate = moveDefinition.clearCoordinate;
                    Vector2Int targetCoordinate = moveDefinition.targetCoordinate;
                    if (chessPiece.team == TEAM.BLACK)
                    {
                        // Black has mirrored target coordinates
                        targetCoordinate.y = -targetCoordinate.y;
                        clearCoordinate.y = -clearCoordinate.y;
                    }
                    if ((clearCoordinate.x != 0 || clearCoordinate.y != 0) && GetChessPiece(clearCoordinate + origin) != null)
                    {
                        // Invalid move: Clear coordinate is occupied!
                        //Debug.Log($"{moveDefinition}: Clear coordinate is occupied!");
                        continue;
                    }
                    if (chessPiece.moved && moveDefinition.firstMove)
                    {
                        // Invalid move: Piece has moved already and the move disallows that!
                        //Debug.Log($"{moveDefinition}: Piece has already moved and the move disallows that!");
                        continue;
                    }
                    if (moveDefinition.captureMode == CAPTURE_MODE.NO_CAPTURE)
                    {
                        // Irrelevant move: Piece cannot capture!
                        //Debug.Log($"{moveDefinition}: Move cannot capture!");
                        continue;
                    }

                    bool repeat = moveDefinition.repeat;
                    Vector2Int coordinate = origin + targetCoordinate;
                    do
                    {
                        if (!IsValidCoordinate(coordinate))
                        {
                            // Invalid move: Coordinate is out of bounds!
                            //Debug.Log($"{moveDefinition}: Coordinate is out of bounds!");
                            repeat = false;
                            continue;
                        }
                        if (coordinate != observedCoordinate)
                        {
                            // Irrelevant move: Coordinate is not the one we're looking for!
                            //Debug.Log($"{moveDefinition}: Coordinate is not the one we're looking for!");

                            ChessPiece targetPiece = GetChessPiece(coordinate);
                            if (!targetPiece.IsUnityNull())
                            {
                                // This move will capture something, but not on the target square
                                repeat = false;
                            }

                            coordinate += targetCoordinate;
                            continue;
                        }

                        // Observed cell is indeed targeted by this very move!
                        //Debug.Log($"{moveDefinition}: Observed cell is indeed targeted by this very move!");
                        //Debug.Log($"Let's break it down!!! There's a {chessPiece.chessPieceDefinition.pieceName} on {origin}");
                        Debug.Log($"CellIsTargeted({observedCoordinate}) -> true");
                        return true;

                    } while (repeat && emergency-- > 0);

                    if (emergency <= 0)
                    {
                        Debug.LogError("ERROR: Infinite loop prevented!");
                    }
                }
            }
        }
        Debug.Log($"CellIsTargeted({observedCoordinate}) -> false");
        return false;
    }
    public List<Move> GetLegalMoves(ChessPiece chessPiece)
    {
        //Debug.Log($"ChessBoard: GetLegalMoves({chessPiece})");
        List<Move> legalMoves = new List<Move>();

        int emergency = 200;
        Vector2Int origin = chessPiece.coordinate;

        // For each move, determine if it is legal or not
        for (int i = 0; i < chessPiece.chessPieceDefinition.moveDefinitions.Count; i++)
        {
            MoveDefinition moveDefinition = chessPiece.chessPieceDefinition.moveDefinitions[i];

            Vector2Int clearCoordinate = moveDefinition.clearCoordinate;
            Vector2Int targetCoordinate = moveDefinition.targetCoordinate;
            if (chessPiece.team == TEAM.BLACK)
            {
                // Black has mirrored target coordinates
                targetCoordinate.y = -targetCoordinate.y;
                clearCoordinate.y = -clearCoordinate.y;
            }

            if ((clearCoordinate.x != 0 || clearCoordinate.y != 0) && GetChessPiece(clearCoordinate + origin) != null)
            {
                // Invalid move: Clear coordinate is occupied!
                //Debug.Log($"{moveDefinition}: Clear coordinate is occupied!");
                continue;
            }
            if (chessPiece.moved && moveDefinition.firstMove)
            {
                // Invalid move: Piece has moved already and the move disallows that!
                //Debug.Log($"{moveDefinition}: Piece has already moved and the move disallows that!");
                continue;
            }

            bool repeat = moveDefinition.repeat;
            Vector2Int coordinate = origin + targetCoordinate;
            do
            {
                if (!IsValidCoordinate(coordinate))
                {
                    // Invalid move: Coordinate is out of bounds!
                    //Debug.Log($"{moveDefinition}: Coordinate is out of bounds!");
                    repeat = false;
                    continue;
                }

                ChessPiece targetPiece = GetChessPiece(coordinate);

                if (!targetPiece.IsUnityNull())
                {
                    if (targetPiece.team == chessPiece.team)
                    {
                        // Invalid move: Target space is occupied by friendly piece!
                        //Debug.Log($"{moveDefinition}: Target space is occupied by friendly piece!");
                        repeat = false;
                        continue;
                    }
                    else if (moveDefinition.captureMode == CAPTURE_MODE.NO_CAPTURE)
                    {
                        // Invalid move: Target space is occupied and cannot be captured!
                        //Debug.Log($"{moveDefinition}: Target space is occupied and cannot be captured!");
                        repeat = false;
                        continue;
                    }
                    else if (moveDefinition.captureMode != CAPTURE_MODE.NO_CAPTURE)
                    {
                        // This move will capture a piece, so don't repeat it anymore
                        repeat = false;
                    }
                }
                else if (moveDefinition.captureMode == CAPTURE_MODE.EXCLUSIVE_CAPTURE)
                {
                    // Invalid move: Target space isn't occupied and is an exclusive capture!
                    //Debug.Log($"{moveDefinition}: Target space isn't occupied and is an exclusive capture!");
                    repeat = false;
                    continue;
                }
                Move move = new Move(chessPiece, targetPiece, origin, coordinate);
                
                if (!KeepsKingSafe(move))
                {
                    // Invalid move: This move doesn't keep the king safe!
                    //Debug.Log($"{moveDefinition}: This move doesn't keep the king safe!");
                    coordinate += targetCoordinate;
                    continue;
                }

                //Debug.Log($"{moveDefinition}: Legal move!");
                legalMoves.Add(move);

                coordinate += targetCoordinate;

            } while (repeat && emergency-- > 0);
        }
        if (emergency <= 0)
        {
            Debug.LogError("ERROR: Infinite loop prevented!");
        }

        //Debug.Log($"ChessBoard: GetLegalMoves({chessPiece}) -> {ListToString(legalMoves)}");
        return legalMoves;
    }
    public ChessPiece GetChessPiece(Vector2Int coordinate)
    {
        if (!IsValidCoordinate(coordinate))
        {
            return null;
        }
        ChessPiece chessPiece = board[coordinate.x, coordinate.y];
        //Debug.Log($"ChessBoard: GetChessPiece({coordinate}) -> {chessPiece}");
        return chessPiece;
    }
    void SwapTurn()
    {
        //Debug.Log($"ChessBoard: SwapTurn()");
        if (activeTeam == TEAM.WHITE)
        {
            SetTurn(TEAM.BLACK);
        }
        else
        {
            SetTurn(TEAM.WHITE);
        }
    }
    void SetTurn(TEAM team)
    {
        activeTeam = team;
    }
    public void PlacePiece(ChessPiece chessPiece)
    {
        //Debug.Log($"ChessBoard: PlacePiece({chessPiece})");
        if (chessPiece.parent.IsUnityNull())
        {
            Debug.LogError($"ERROR: {chessPiece}'s parent is null!");
        }
        board[chessPiece.coordinate.x, chessPiece.coordinate.y] = chessPiece;
    }

    // Data
    [SerializeField] ChessBoardPrefab _parent;
    public ChessBoardPrefab parent
    {
        get { return _parent; }
        set { _parent = value; }
    }
    [SerializeField] ChessPiece[,] _board;
    public ChessPiece[,] board
    {
        get { return _board; }
        set { _board = value; }
    }
    [SerializeField] TEAM _activeTeam;
    public TEAM activeTeam
    {
        get { return _activeTeam; }
        set { _activeTeam = value; }
    }
    [SerializeField] bool _gameOver;
    public bool gameOver
    {
        get { return _gameOver; }
        set { _gameOver = value; }
    }
}
