using UnityEngine;

public class ChessBoardPrefab : MonoBehaviour
{
    [SerializeField] ChessBoard chessBoard;
    [SerializeField] Color lightSquareColor;
    [SerializeField] Color darkSquareColor;
    [SerializeField] ChessBoardCellPrefab chessBoardCellPrefab;
    [SerializeField] ChessBoardCellPrefab[,] _chessBoardCells;
    [SerializeField] ChessPiecePrefab chessPiecePrefab;
    public ChessBoardCellPrefab[,] chessBoardCells
    {
        get { return _chessBoardCells; }
        set { _chessBoardCells = value; }
    }
    public void OnPlacePiece(int x, int y, ChessPiece _chessPiece)
    {
        ChessBoardCellPrefab chessBoardCell = chessBoardCells[x, y];
        ChessPiecePrefab chessPiece = Instantiate(chessPiecePrefab, chessBoardCell.transform);
        chessPiece.Initialize(_chessPiece);
        AttachPiece(chessBoardCell, chessPiece);
    }
    void AttachPiece(ChessBoardCellPrefab chessBoardCell, ChessPiecePrefab chessPiece)
    {
        chessPiece.transform.SetParent(chessBoardCell.transform);
        chessPiece.transform.SetSiblingIndex(0);
        chessPiece.GetComponent<RectTransform>().sizeDelta = new Vector4(0, 0, 0, 0);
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
                chessBoardCell.Initialize(column, row);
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
