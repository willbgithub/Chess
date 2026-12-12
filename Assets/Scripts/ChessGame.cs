using Unity.VisualScripting;
using UnityEngine;

public class ChessGame : MonoBehaviour
{
    [SerializeField] Transform boardCellContainer;

    [SerializeField] GameObject boardCellPrefab;

    [SerializeField] ChessPiece pawnPrefab;
    [SerializeField] ChessPiece knightPrefab;
    [SerializeField] ChessPiece bishopPrefab;
    [SerializeField] ChessPiece rookPrefab;
    [SerializeField] ChessPiece queenPrefab;
    [SerializeField] ChessPiece kingPrefab;

    [SerializeField] GameObject chessPiecePrefab;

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

                boardCell.coordinate = coordinate;

                // White backrank
                if (row == 0)
                {
                    if (column == 0 || column == 7)
                    {
                        ChessPieceObject rook = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                        rook.Initialize(rookPrefab, ChessPieceObject.TEAM.WHITE, coordinate);
                    }
                    else if (column == 1 || column == 6)
                    {
                        ChessPieceObject knight = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                        knight.Initialize(knightPrefab, ChessPieceObject.TEAM.WHITE, coordinate);
                    }
                    else if (column == 2 || column == 5)
                    {
                        ChessPieceObject bishop = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                        bishop.Initialize(bishopPrefab, ChessPieceObject.TEAM.WHITE, coordinate);
                    }
                    else if (column == 3)
                    {
                        ChessPieceObject queen = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                        queen.Initialize(queenPrefab, ChessPieceObject.TEAM.WHITE, coordinate);
                    }
                    else
                    {
                        ChessPieceObject king = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                        king.Initialize(kingPrefab, ChessPieceObject.TEAM.WHITE, coordinate);
                    }
                }
                // White pawns
                else if (row == 1)
                {
                    ChessPieceObject pawn = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                    pawn.Initialize(pawnPrefab, ChessPieceObject.TEAM.WHITE, coordinate);
                }
                // Black pawns
                else if (row == 6)
                {
                    ChessPieceObject pawn = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                    pawn.Initialize(pawnPrefab, ChessPieceObject.TEAM.BLACK, coordinate);
                }
                // Black backrank
                else if (row == 7)
                {
                    if (column == 0 || column == 7)
                    {
                        ChessPieceObject rook = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                        rook.Initialize(rookPrefab, ChessPieceObject.TEAM.BLACK, coordinate);
                    }
                    else if (column == 1 || column == 6)
                    {
                        ChessPieceObject knight = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                        knight.Initialize(knightPrefab, ChessPieceObject.TEAM.BLACK, coordinate);
                    }
                    else if (column == 2 || column == 5)
                    {
                        ChessPieceObject bishop = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                        bishop.Initialize(bishopPrefab, ChessPieceObject.TEAM.BLACK, coordinate);
                    }
                    else if (column == 3)
                    {
                        ChessPieceObject queen = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                        queen.Initialize(queenPrefab, ChessPieceObject.TEAM.BLACK, coordinate);
                    }
                    else
                    {
                        ChessPieceObject king = Instantiate(chessPiecePrefab, boardCell.transform).GetComponent<ChessPieceObject>();
                        king.Initialize(kingPrefab, ChessPieceObject.TEAM.BLACK, coordinate);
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
