using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Overlays;
using UnityEngine;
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
        moveHistory = new List<Move>();
    }
    public ChessBoard(ChessBoard chessBoard)
    {
        //Debug.Log("ChessBoard: Copy Constructor");
        board = new ChessPiece[8, 8];
        moveHistory = new List<Move>();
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
        //Debug.Log($"ChessBoard: KingIsSafe({team}) -> {safe}");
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
        move.mover.moves.Add(move);

        SwapTurn();
    }
    public void OnPromotion(ChessPieceDefinition choice)
    {
        Debug.Log($"ChessBoard: OnPromotion({choice})");
        promotionMove.mover.Promote(choice);
        ExecuteMoveStage2(promotionMove);
    }
    public void ExecuteMove(Move move)
    {
        //Debug.Log($"ChessBoard: ExecuteMove({move})");
        board[move.originCoordinate.x, move.originCoordinate.y] = null;
        if (move.moveDefinition.castle)
        {
            // Move king 2 spaces towards rook
            Vector2Int kingPosition = new Vector2Int(2, 0);
            Vector2Int rookPosition = new Vector2Int(1, 0);
            Vector2Int rookOrigin = new Vector2Int(7, move.originCoordinate.y);
            if (move.targetCoordinate.x == 2)
            {
                kingPosition.x = -2;
                rookPosition.x = -1;
                rookOrigin.x = 0;
            }
            kingPosition += move.mover.coordinate;
            board[kingPosition.x, kingPosition.y] = move.mover;
            move.mover.coordinate = kingPosition;

            // Move rook to the left/right of the king's origin coordinate
            rookPosition += move.originCoordinate;
            board[rookOrigin.x, rookOrigin.y] = null;
            board[rookPosition.x, rookPosition.y] = move.target;
            move.target.coordinate = rookPosition;
            
        }
        else
        {
            if (!move.target.IsUnityNull())
            {
                OnCapture(move.target);
            }
            board[move.targetCoordinate.x, move.targetCoordinate.y] = move.mover;
            move.mover.coordinate = move.targetCoordinate;
        }
        if (move.moveDefinition.enPassant)
        {
            Vector2Int capturedPawnCoordinate = move.originCoordinate + move.moveDefinition.targetCoordinate;
            board[capturedPawnCoordinate.x, capturedPawnCoordinate.y] = null;
        }
        move.mover.moves.Add(move);

        bool proceed = true;
        if (move.mover.chessPieceDefinition.tags.Contains(TAG.PROMOTABLE))
        {
            if ((move.mover.team != TEAM.WHITE || move.mover.coordinate.y != 7) && (move.mover.team != TEAM.BLACK || move.mover.coordinate.y != 0))
            {
                // Cannot promote; piece not on opposite rank!
                Debug.Log($"Promotion invalid: Piece not on opposite rank!");
            }
            else
            {
                proceed = false;
                promotionMove = move;
                if (!parent.IsUnityNull())
                {
                    parent.OnPromotionPrompt();
                }
                else
                {
                    OnPromotion(Resources.Load("ChessPieceDefinitions/QueenDefinition") as ChessPieceDefinition);
                }
            }
        }
        if (proceed)
        {
            ExecuteMoveStage2(move);
        }

    }
    void ExecuteMoveStage2(Move move)
    {
        if (!parent.IsUnityNull())
        {
            if (move.mover.chessPieceDefinition.tags.Contains(TAG.NOISY))
            {
                Debug.Log("MAKE SOME NOISE!");
            }
            parent.OnExecuteMove(move);
        }

        SwapTurn();

        moveHistory.Add(move);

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

        // Move did not end the game
        if (!parent.IsUnityNull())
        {
            bool soundPlayed = false;
            if (move.moveDefinition.castle)
            {
                parent.OnCastle();
                soundPlayed = true;
            }
            if (!KingIsSafe(activeTeam))
            {
                parent.OnMoveCheck();
                soundPlayed = true;
            }
            if (!promotionMove.IsUnityNull())
            {
                parent.OnPromote();
                soundPlayed = true;
            }
            if (!move.target.IsUnityNull() && !soundPlayed)
            {
                parent.PlayCaptureNoise();
                soundPlayed = true;
            }
            
            
            if (!soundPlayed)
            {
                if (activeTeam == TEAM.WHITE)
                {
                    parent.OnMove(TEAM.BLACK);
                }
                else
                {
                    parent.OnMove(TEAM.WHITE);
                }
            }
        }
        promotionMove = null;
    }
    public void UndoLastMove()
    {
        Debug.Log($"ChessBoard: UndoLastMove()");
        if (moveHistory.Count == 0)
        {
            return;
        }
        Move move = moveHistory[moveHistory.Count - 1];

        if (move.moveDefinition.castle)
        {
            Vector2Int kingPosition = new Vector2Int(2, 0);
            Vector2Int rookPosition = new Vector2Int(1, 0);
            Vector2Int rookOrigin = new Vector2Int(7, move.originCoordinate.y);
            if (move.targetCoordinate.x == 2)
            {
                kingPosition.x = -2;
                rookPosition.x = -1;
                rookOrigin.x = 0;
            }
            kingPosition += move.originCoordinate;
            // Move king back to origin point
            board[move.originCoordinate.x, move.originCoordinate.y] = move.mover;
            move.mover.coordinate = move.originCoordinate;
            board[kingPosition.x, kingPosition.y] = null;

            // Move back to the origin point
            board[rookOrigin.x, rookOrigin.y] = move.target;
            rookPosition += move.originCoordinate;
            
            board[rookPosition.x, rookPosition.y] = null;
            move.target.coordinate = rookOrigin;
        }
        else
        {
            // Bring mover back
            board[move.originCoordinate.x, move.originCoordinate.y] = move.mover;
            move.mover.coordinate = move.originCoordinate;
            move.mover.Promote(move.moverOriginal.chessPieceDefinition);

            if (!move.target.IsUnityNull())
            {
                // Respawn the target back on its square
                ChessPiece target = move.target;
                if (!parent.IsUnityNull())
                {
                    parent.PlacePiece(target);
                }
                else
                {
                    PlacePiece(target);
                }
            }
            else
            {
                board[move.targetCoordinate.x, move.targetCoordinate.y] = null;
            }
        }
        if (move.moveDefinition.enPassant)
        {
            Vector2Int capturedPawnCoordinate = move.originCoordinate + move.moveDefinition.targetCoordinate;
            board[capturedPawnCoordinate.x, capturedPawnCoordinate.y] = move.target;
        }
        move.mover.moves.RemoveAt(move.mover.moves.Count-1);

        if (!parent.IsUnityNull())
        {
            parent.OnUndoMove(move);
        }

        SwapTurn();

        moveHistory.RemoveAt(moveHistory.Count - 1);

        gameOver = false;

        if (!parent.IsUnityNull())
        {
            bool soundPlayed = false;
            if (move.moveDefinition.castle)
            {
                parent.OnCastle();
                soundPlayed = true;
            }
            if (!KingIsSafe(activeTeam))
            {
                parent.OnMoveCheck();
                soundPlayed = true;
            }
            if (!promotionMove.IsUnityNull())
            {
                parent.OnPromote();
                soundPlayed = true;
            }
            if (!move.target.IsUnityNull() && !soundPlayed)
            {
                parent.PlayCaptureNoise();
                soundPlayed = true;
            }


            if (!soundPlayed)
            {
                if (activeTeam == TEAM.WHITE)
                {
                    parent.OnMove(TEAM.BLACK);
                }
                else
                {
                    parent.OnMove(TEAM.WHITE);
                }
            }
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
                //Debug.Log($"ChessBoard: HasLegalMoves({team}) -> true");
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
        if (parent.IsUnityNull())
        {
            return;
        }
        parent.OnCapture(chessPiece);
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
                // For each move it has, check if it targets the coordinate cell and is an attack, and is legal (ignoring king safety)
                Vector2Int origin = new Vector2Int(column, row);
                for (int i = 0; i < chessPiece.chessPieceDefinition.moveDefinitions.Count; i++)
                {
                    MoveDefinition moveDefinition = chessPiece.chessPieceDefinition.moveDefinitions[i];

                    List<Vector2Int> clearCoordinates = Clone(moveDefinition.clearCoordinates);
                    Vector2Int targetCoordinate = moveDefinition.targetCoordinate;
                    if (chessPiece.team == TEAM.BLACK)
                    {
                        // Black has mirrored target coordinates
                        targetCoordinate.y = -targetCoordinate.y;
                        for (int j = 0; j < clearCoordinates.Count; j++)
                        {
                            clearCoordinates[j] = new Vector2Int(clearCoordinates[j].x, -clearCoordinates[j].y);
                        }
                    }
                    for (int j = 0; j < clearCoordinates.Count; j++)
                    {
                        if (GetChessPiece(clearCoordinates[j] + chessPiece.coordinate) != null)
                        {
                            // Invalid move: Clear coordinate is occupied!
                            //Debug.Log($"{moveDefinition}: Clear coordinate is occupied!");
                            continue;
                        }
                    }
                    if (chessPiece.moves.Count > 0 && moveDefinition.firstMove)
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
                        //Debug.Log($"CellIsTargeted({observedCoordinate}) -> true");
                        return true;

                    } while (repeat && emergency-- > 0);

                    if (emergency <= 0)
                    {
                        Debug.LogError("ERROR: Infinite loop prevented!");
                    }
                }
            }
        }
        //Debug.Log($"CellIsTargeted({observedCoordinate}) -> false");
        return false;
    }
    public List<Move> GetLegalMoves(ChessPiece chessPiece)
    {
        //Debug.Log($"ChessBoard: GetLegalMoves({chessPiece})");
        List<Move> legalMoves = new List<Move>();

        // For each move definition, add its legal moves
        for (int i = 0; i < chessPiece.chessPieceDefinition.moveDefinitions.Count; i++)
        {
            MoveDefinition moveDefinition = chessPiece.chessPieceDefinition.moveDefinitions[i];
            legalMoves.AddRange(GetLegalMoves(chessPiece, moveDefinition));
        }

        //Debug.Log($"ChessBoard: GetLegalMoves({chessPiece}) -> {ListToString(legalMoves)}");
        return legalMoves;
    }
    List<Move> GetLegalMoves(ChessPiece mover, MoveDefinition moveDefinition)
    {
        int emergency = 200;
        List<Move> legalMoves = new List<Move>();
        List<Vector2Int> clearCoordinates = Clone(moveDefinition.clearCoordinates);
        Vector2Int targetCoordinate = moveDefinition.targetCoordinate;
        if (mover.team == TEAM.BLACK)
        {
            // Black has mirrored target coordinates
            targetCoordinate.y = -targetCoordinate.y;
            for (int i = 0; i < clearCoordinates.Count; i++)
            {
                clearCoordinates[i] = new Vector2Int(clearCoordinates[i].x, -clearCoordinates[i].y);
            }
        }
        for (int i = 0; i < clearCoordinates.Count; i++)
        {
            if (GetChessPiece(clearCoordinates[i] + mover.coordinate) != null)
            {
                // Invalid move: Clear coordinate is occupied!
                //Debug.Log($"{moveDefinition}: Clear coordinate {clearCoordinates[i] + mover.coordinate} is occupied!");
                return legalMoves;
            }
        }
        if (mover.moves.Count > 0 && moveDefinition.firstMove)
        {
            // Invalid move: Piece has moved already and the move disallows that!
            //Debug.Log($"{moveDefinition}: Piece has already moved and the move disallows that!");
            return legalMoves;
        }

        Vector2Int coordinate = mover.coordinate + targetCoordinate;

        bool repeat = moveDefinition.repeat;
        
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
                if (targetPiece.team == mover.team)
                {
                    if (moveDefinition.castle)
                    {
                        if (targetPiece.moves.Count > 0)
                        {
                            // Invalid castle: Rook has moved!
                            //Debug.Log($"{moveDefinition}: Rook has moved!");
                            continue;
                        }
                        bool safe = true;
                        for (int i = 0; i < clearCoordinates.Count; i++)
                        {
                            if (!CellIsTargeted(clearCoordinates[i] + mover.coordinate, mover.team) || clearCoordinates[i].x == -3)
                            {
                                continue;
                            }
                            safe = false;
                            break;
                        }
                        if (!safe)
                        {
                            // Invalid castle: King would pass through a check!
                            //Debug.Log($"{moveDefinition}: King would pass through a check!");
                            continue;
                        }
                        if (CellIsTargeted(mover.coordinate, mover.team))
                        {
                            // Invalid castle: King is in check!
                            //Debug.Log($"{moveDefinition}: King is in check!");
                            continue;

                        }
                        //Debug.Log($"{moveDefinition}: Legal move!");
                        Vector2Int kingTargetCoordinate = mover.coordinate + new Vector2Int(2, 0);
                        if (moveDefinition.targetCoordinate.x < 0)
                        {
                            kingTargetCoordinate.x -= 4;
                        }
                        legalMoves.Add(new Move(moveDefinition, mover, targetPiece, mover.coordinate, kingTargetCoordinate));
                        continue;
                    }
                    else
                    {
                        // Invalid move: Target space is occupied by friendly piece!
                        //Debug.Log($"{moveDefinition}: Target space is occupied by friendly piece!");
                        repeat = false;
                        continue;
                    }
                }
                else if (moveDefinition.enPassant)
                {
                    Move lastMove = moveHistory[moveHistory.Count - 1];
                    if (lastMove.mover != targetPiece || lastMove.moveDefinition != Resources.Load("MoveDefinitions/Pawn/PawnForward2") as MoveDefinition)
                    {
                        // Invalid en passant: the targeted piece does not meet the requirements!
                        //Debug.Log($"{moveDefinition}: the targeted piece does not meet the requirements!");
                        continue;
                    }
                    //Debug.Log($"{moveDefinition}: Legal move!");
                    Vector2Int pawnTargetCoordinate = new Vector2Int(moveDefinition.targetCoordinate.x, 1);
                    if (mover.team == TEAM.BLACK)
                    {
                        pawnTargetCoordinate.y = -1;
                    }
                    pawnTargetCoordinate += mover.coordinate;
                    legalMoves.Add(new Move(moveDefinition, mover, targetPiece, mover.coordinate, pawnTargetCoordinate));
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
            Move move = new Move(moveDefinition, mover, targetPiece, mover.coordinate, coordinate);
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
        set
        {
            _gameOver = value;
            if (value && !parent.IsUnityNull())
            {
                parent.OnGameEnd();
            }
        }
    }
    [SerializeField] List<Move> _moveHistory;
    public List<Move> moveHistory
    {
        get { return _moveHistory; }
        set { _moveHistory = value; }
    }
    [SerializeField] Move _promotionMove;
    public Move promotionMove
    {
        get { return _promotionMove; }
        set { _promotionMove = value; }
    }
}
