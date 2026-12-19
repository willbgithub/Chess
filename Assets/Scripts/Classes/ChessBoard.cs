using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static GameManager;
using static UnityEngine.UI.Image;
public class ChessBoard
{

    ChessPieceDefinition pawnDefinition;
    ChessPieceDefinition knightDefinition;
    ChessPieceDefinition bishopDefinition;
    ChessPieceDefinition rookDefinition;
    ChessPieceDefinition queenDefinition;
    ChessPieceDefinition kingDefinition;

    // Constructor
    public ChessBoard()
    {
        Debug.Log("ChessBoard: Constructor");
        InitializeDefinitions();
        SetUpBoard();
        DisplayBoard();
    }

    // Functions
    List<Move> GetLegalMoves(ChessPiece chessPiece)
    {
        List<Move> legalMoves = new List<Move>();

        int emergency = 200;
        Vector2Int origin = GetCoordinate(chessPiece);

        // For each move, determine if it is legal or not
        for (int i = 0; i < chessPiece.chessPieceDefinition.moveDefinitions.Count; i++)
        {
            MoveDefinition moveDefinition = chessPiece.chessPieceDefinition.moveDefinitions[i];

            Debug.Log($"Analyzing move {moveDefinition}");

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
                Debug.Log("Clear coordinate is occupied!");
                continue;
            }
            if (chessPiece.moved && moveDefinition.firstMove)
            {
                // Invalid move: Piece has moved already and the move disallows that!
                Debug.Log("Piece has already moved and the move disallows that!");
                continue;
            }

            bool repeat = moveDefinition.repeat;
            Vector2Int coordinate = origin + targetCoordinate;
            do
            {
                if (!IsValidCoordinate(coordinate))
                {
                    // Invalid move: Coordinate is out of bounds!
                    Debug.Log("Coordinate is out of bounds!");
                    repeat = false;
                    continue;
                }

                ChessPiece targetPiece = GetChessPiece(coordinate);

                if (!targetPiece.IsUnityNull())
                {
                    if (targetPiece.team == chessPiece.team)
                    {
                        // Invalid move: Target space is occupied by friendly piece!
                        Debug.Log("Target space is occupied by friendly piece!");
                        repeat = false;
                        continue;
                    }
                    else if (moveDefinition.captureMode == CAPTURE_MODE.NO_CAPTURE)
                    {
                        // Invalid move: Target space is occupied and cannot be captured!
                        Debug.Log("Target space is occupied and cannot be captured!");
                        repeat = false;
                        continue;
                    }
                    else if (moveDefinition.captureMode == CAPTURE_MODE.CAPTURE)
                    {
                        // This move will capture a piece, so don't repeat it anymore
                        repeat = false;
                    }
                }
                else if (moveDefinition.captureMode == CAPTURE_MODE.EXCLUSIVE_CAPTURE)
                {
                    // Invalid move: Target space isn't occupied and is an exclusive capture!
                    Debug.Log("Target space isn't occupied and is an exclusive capture!");
                    repeat = false;
                    continue;
                }
                Move move = new Move(chessPiece, coordinate);
                // Add check for if it results in king danger

                Debug.Log("Legal move!");
                legalMoves.Add(move);

                coordinate += targetCoordinate;

                emergency--;

            } while (repeat && emergency > 0);
        }

        return legalMoves;
    }
    Vector2Int GetCoordinate(ChessPiece chessPiece)
    {
        for (int row = 0; row < 8; row++)
        {
            for (int column = 0; column < 8; column++)
            {
                if (board[column, row] == chessPiece)
                {
                    return new Vector2Int(column, row);
                }
            }
        }
        Debug.LogError($"ERROR: Could not find {chessPiece}!");
        return new Vector2Int(0, 0);
    }
    ChessPiece GetChessPiece(Vector2Int coordinate)
    {
        return board[coordinate.x, coordinate.y];
    }
    void SwapTurn()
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
    void SetTurn(TEAM team)
    {
        activeTeam = team;
    }
    void DisplayBoard()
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
                board[column, 0] = new ChessPiece(rookDefinition, TEAM.WHITE);
                board[column, 7] = new ChessPiece(rookDefinition, TEAM.BLACK);
            }
            else if (column == 1 || column == 6)
            {
                board[column, 0] = new ChessPiece(knightDefinition, TEAM.WHITE);
                board[column, 7] = new ChessPiece(knightDefinition, TEAM.BLACK);
            }
            else if (column == 2 || column == 5)
            {
                board[column, 0] = new ChessPiece(bishopDefinition, TEAM.WHITE);
                board[column, 7] = new ChessPiece(bishopDefinition, TEAM.BLACK);
            }
            board[column, 1] = new ChessPiece(pawnDefinition, TEAM.WHITE);
            board[column, 6] = new ChessPiece(pawnDefinition, TEAM.BLACK);
        }
        board[3, 0] = new ChessPiece(queenDefinition, TEAM.WHITE);
        board[3, 7] = new ChessPiece(queenDefinition, TEAM.BLACK);
        board[4, 0] = new ChessPiece(kingDefinition, TEAM.WHITE);
        board[4, 7] = new ChessPiece(kingDefinition, TEAM.BLACK);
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
