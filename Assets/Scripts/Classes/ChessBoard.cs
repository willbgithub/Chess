using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System;
using static GameManager;
using static UnityEngine.UI.Image;
[Serializable]
public class ChessBoard
{

    static ChessPieceDefinition pawnDefinition;
    static ChessPieceDefinition knightDefinition;
    static ChessPieceDefinition bishopDefinition;
    static ChessPieceDefinition rookDefinition;
    static ChessPieceDefinition queenDefinition;
    static ChessPieceDefinition kingDefinition;

    // Constructor
    public ChessBoard(ChessBoardPrefab parent)
    {
        Debug.Log("ChessBoard: Constructor");
        this.parent = parent;
        InitializeDefinitions();
        SetUpBoard();
    }
    public ChessBoard(ChessBoard chessBoard)
    {
        Debug.Log("ChessBoard: Copy Constructor");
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
    // Returns whether the move keeps the active player's king safe or not
    public bool KeepsKingSafe(Move move)
    {
        Debug.Log($"ChessBoard: KeepsKingSafe({move})");
        ChessBoard clone = new ChessBoard(this);
        clone.ExecuteMove(move);
        bool safe = clone.KingIsSafe(activeTeam);
        Debug.Log($"ChessBoard: KeepsKingSafe({move}) -> {safe}");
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
                if (piece.IsUnityNull() || piece.team != team || piece.chessPieceDefinition != kingDefinition)
                {
                    continue;
                }
                Vector2Int value = new Vector2Int(column, row);
                Debug.Log($"GetKing({team}) -> {value}");
                return value;
            }
        }
        Debug.LogError("ERROR: Could not find king!");
        return new Vector2Int(-1, -1);
    }
    public void ExecuteMove(Move move)
    {
        Debug.Log($"ChessBoard: ExecuteMove({move})");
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
        parent.OnExecuteMove(move);
    }
    void OnCapture(ChessPiece chessPiece)
    {
        Debug.Log($"OnCapture({chessPiece})");
        parent.OnCapture(chessPiece);
    }
    // Returns whether the cell is targeted by an enemy piece
    public bool CellIsTargeted(Vector2Int observedCoordinate, TEAM victim)
    {
        Debug.Log("CellIsTargeted({observedCoordinate})");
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
                            emergency--;
                            continue;
                        }

                        // Observed cell is indeed targeted by this very move!
                        Debug.Log($"{moveDefinition}: Observed cell is indeed targeted by this very move!");
                        Debug.Log($"Let's break it down!!! There's a {chessPiece.chessPieceDefinition.pieceName} on {origin}");
                        Debug.Log($"CellIsTargeted({observedCoordinate}) -> true");
                        return true;

                    } while (repeat && emergency > 0);

                    if (emergency <= 0)
                    {
                        Debug.LogError("ERROR: Infinite loop prevented!");
                    }
                }
            }
        }
        Debug.Log("CellIsTargeted({observedCoordinate}) -> false");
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
                if (!targetPiece.IsUnityNull())
                {
                    Debug.Log($"targetPiece: {targetPiece}, targetPiece.parent: {targetPiece.parent}");
                }
                Move move = new Move(chessPiece, targetPiece, origin, coordinate);
                // Add check for if it results in king danger

                //Debug.Log($"{moveDefinition}: Legal move!");
                legalMoves.Add(move);

                coordinate += targetCoordinate;

                emergency--;

            } while (repeat && emergency > 0);
        }
        if (emergency <= 0)
        {
            Debug.LogError("ERROR: Infinite loop prevented!");
        }

        Debug.Log($"ChessBoard: GetLegalMoves({chessPiece}) -> {ListToString(legalMoves)}");
        return legalMoves;
    }
    public ChessPiece GetChessPiece(Vector2Int coordinate)
    {
        ChessPiece chessPiece = board[coordinate.x, coordinate.y];
        Debug.Log($"ChessBoard: GetChessPiece({coordinate}) -> {chessPiece}");
        if (!chessPiece.IsUnityNull() && chessPiece.parent.IsUnityNull())
        {
            Debug.LogError($"ERROR: {chessPiece}'s parent is null!");
        }
        return chessPiece;
    }
    void SwapTurn()
    {
        Debug.Log($"ChessBoard: SwapTurn()");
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
    public void DisplayBoard()
    {
        string msg = "";
        for (int row = 7; row >= 0; row--)
        {
            for (int column = 0; column < 8; column++)
            {
                ChessPiece chessPiece = board[column, row];
                char character = '.';
                if (chessPiece.IsUnityNull())
                {
                    msg += character;
                    continue;
                }

                if (chessPiece.chessPieceDefinition == pawnDefinition)
                {
                    character = 'p';
                }
                else if (chessPiece.chessPieceDefinition == knightDefinition)
                {
                    character = 'h';
                }
                else if (chessPiece.chessPieceDefinition == bishopDefinition)
                {
                    character = 'b';
                }
                else if (chessPiece.chessPieceDefinition == rookDefinition)
                {
                    character = 'r';
                }
                else if (chessPiece.chessPieceDefinition == queenDefinition)
                {
                    character = 'q';
                }
                else if (chessPiece.chessPieceDefinition == kingDefinition)
                {
                    character = 'k';
                }

                if (chessPiece.team == TEAM.BLACK)
                {
                    character = char.ToUpper(character);
                }
                msg += character;
            }
            msg += "\n";
        }
        Debug.Log(msg);
    }
    void SetUpBoard()
    {
        Debug.Log("ChessBoard: SetUpBoard()");

        board = new ChessPiece[8, 8];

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
    void PlacePiece(ChessPiece chessPiece)
    {
        Debug.Log($"ChessBoard: PlacePiece({chessPiece}) at {chessPiece.coordinate.x},{chessPiece.coordinate.y}");
        if (!parent.IsUnityNull())
        {
            parent.OnPlacePiece(chessPiece);
        }
        board[chessPiece.coordinate.x, chessPiece.coordinate.y] = chessPiece;
    }
    void InitializeDefinitions()
    {
        Debug.Log("ChessBoard: InitializeDefinitions()");
        pawnDefinition = Resources.Load("ChessPieceDefinitions/PawnDefinition") as ChessPieceDefinition;
        knightDefinition = Resources.Load("ChessPieceDefinitions/KnightDefinition") as ChessPieceDefinition;
        bishopDefinition = Resources.Load("ChessPieceDefinitions/BishopDefinition") as ChessPieceDefinition;
        rookDefinition = Resources.Load("ChessPieceDefinitions/RookDefinition") as ChessPieceDefinition;
        queenDefinition = Resources.Load("ChessPieceDefinitions/QueenDefinition") as ChessPieceDefinition;
        kingDefinition = Resources.Load("ChessPieceDefinitions/KingDefinition") as ChessPieceDefinition;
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
}
