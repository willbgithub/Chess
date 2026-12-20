using UnityEngine;
using UnityEngine.UI;
using static GameManager;

public class ChessPiecePrefab : MonoBehaviour
{
    
    [SerializeField] Image image;
    [SerializeField] ChessPiece _chessPiece;
    public ChessPiece chessPiece
    {
        get { return _chessPiece; }
        set
        {
            _chessPiece = value;

            value.parent = this;

            name = value.chessPieceDefinition.pieceName;

            image.sprite = value.chessPieceDefinition.whiteSprite;
            if (value.team == TEAM.BLACK)
            {
                image.sprite = value.chessPieceDefinition.blackSprite;
            }
        }
    }
    public void Initialize(ChessPiece chessPiece)
    {
        //Debug.Log($"ChessPiecePrefab: Initialize({chessPiece})");
        this.chessPiece = new ChessPiece(chessPiece);
    }
    public override string ToString()
    {
        return name;
    }
    void Awake()
    {
        //Debug.Log("ChessPiecePrefab: Awake()");
    }
    void Start()
    {
        //Debug.Log("ChessPiecePrefab: Start()");
    }
    void Update()
    {
        
    }
}
