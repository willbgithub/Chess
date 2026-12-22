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

    [SerializeField] AudioClip audioCapture;
    [SerializeField] AudioClip audioCastle;
    [SerializeField] AudioClip audioGameEnd;
    [SerializeField] AudioClip audioGameStart;
    [SerializeField] AudioClip audioMoveCheck;
    [SerializeField] AudioClip audioMoveBlack;
    [SerializeField] AudioClip audioMoveWhite;
    [SerializeField] AudioClip audioPromote;

    [SerializeField] AudioSource audioManager;

    void PlaySound(AudioClip sound)
    {
        if (audioManager.isPlaying)
        {
            AudioSource newAudioSource = Instantiate(new GameObject()).AddComponent<AudioSource>();
            newAudioSource.resource = sound;
            newAudioSource.Play();
        }
        else
        {
            audioManager.resource = sound;
            audioManager.Play();
        }
    }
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

    public void OnCapture()
    {
        PlaySound(audioCapture);
    }
    public void OnCastle()
    {
        PlaySound(audioCastle);
    }
    public void OnGameEnd()
    {
        PlaySound(audioGameEnd);
    }
    public void OnMoveCheck()
    {
        PlaySound(audioMoveCheck);
    }
    public void OnMove(TEAM team)
    {
        if (team == TEAM.WHITE)
        {
            PlaySound(audioMoveWhite);
        }
        else
        {
            PlaySound(audioMoveBlack);
        }
    }
    public void OnPromote()
    {
        PlaySound(audioPromote);
    }

    // Built-in
    void Awake()
    {

    }
    void Start()
    {
        promotionPanel.SetActive(false);
        PlaySound(audioGameStart);
    }
    void Update()
    {
        
    }
}
