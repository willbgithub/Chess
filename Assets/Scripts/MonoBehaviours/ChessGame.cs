using UnityEngine;
using UnityEngine.UI;
using static GameManager;

public class ChessGame : MonoBehaviour
{
    [SerializeField] ChessBoardPrefab chessBoard;
    [SerializeField] GameObject promotionPanel;

    [SerializeField] ChessPieceDefinition queenDefinition;
    [SerializeField] ChessPieceDefinition rookDefinition;
    [SerializeField] ChessPieceDefinition bishopDefinition;
    [SerializeField] ChessPieceDefinition knightDefinition;

    [SerializeField] Image queenImage;
    [SerializeField] Image rookImage;
    [SerializeField] Image bishopImage;
    [SerializeField] Image knightImage;

    public void OnPromotionPrompt(TEAM team)
    {
        promotionPanel.SetActive(true);
        if (team == TEAM.WHITE)
        {
            queenImage.sprite = queenDefinition.whiteSprite;
            rookImage.sprite = rookDefinition.whiteSprite;
            bishopImage.sprite = bishopDefinition.whiteSprite;
            knightImage.sprite = knightDefinition.whiteSprite;
        }
        else
        {
            queenImage.sprite = queenDefinition.blackSprite;
            rookImage.sprite = rookDefinition.blackSprite;
            bishopImage.sprite = bishopDefinition.blackSprite;
            knightImage.sprite = knightDefinition.blackSprite;
        }
    }
    public void OnQueenButtonPressed()
    {
        chessBoard.OnPromote(queenDefinition);
        promotionPanel.SetActive(false);
    }
    public void OnRookButtonPressed()
    {
        chessBoard.OnPromote(rookDefinition);
        promotionPanel.SetActive(false);
    }
    public void OnBishopButtonPressed()
    {
        chessBoard.OnPromote(bishopDefinition);
        promotionPanel.SetActive(false);
    }
    public void OnKnightButtonPressed()
    {
        chessBoard.OnPromote(knightDefinition);
        promotionPanel.SetActive(false);
    }
    public void OnUndoButtonPressed()
    {
        chessBoard.UndoLastMove();
    }

    // Built-in
    void Awake()
    {

    }
    void Start()
    {
        promotionPanel.SetActive(false);
    }
    void Update()
    {
        
    }
}
