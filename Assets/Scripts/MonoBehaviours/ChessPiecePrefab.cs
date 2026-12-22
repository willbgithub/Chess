using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static GameManager;
using static UnityEngine.Rendering.DebugUI;

public class ChessPiecePrefab : MonoBehaviour
{
    
    [SerializeField] Image image;
    [SerializeField] GameObject selectedImage;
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
    public void OnPromotion()
    {
        name = chessPiece.chessPieceDefinition.pieceName;
        image.sprite = chessPiece.chessPieceDefinition.whiteSprite;
        if (chessPiece.team == TEAM.BLACK)
        {
            image.sprite = chessPiece.chessPieceDefinition.blackSprite;
        }
    }
    public void Initialize(ChessPiece chessPiece)
    {
        //Debug.Log($"ChessPiecePrefab: Initialize({chessPiece})");
        this.chessPiece = chessPiece;
        SetSelected(false);
    }
    public void SetSelected(bool selected)
    {
        selectedImage.SetActive(selected);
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
