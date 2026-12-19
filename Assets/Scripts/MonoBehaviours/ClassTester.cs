using UnityEngine;
using static GameManager;

public class ClassTester : MonoBehaviour
{
    [SerializeField] ChessBoard chessBoard;

    void Start()
    {
        Debug.Log("ClassTester: Start");

        chessBoard = new ChessBoard();

        

        //chessBoard.DisplayBoard();
        Move move = chessBoard.GetLegalMoves(chessBoard.GetChessPiece(new Vector2Int(4, 1)))[0];
        chessBoard.KeepsKingSafe(move);
        //chessBoard.ExecuteMove(move);

        //chessBoard.DisplayBoard();
    }
}
