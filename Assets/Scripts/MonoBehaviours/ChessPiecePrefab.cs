using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static GameManager;
using static UnityEngine.Rendering.DebugUI;

public class ChessPiecePrefab : MonoBehaviour
{
    [SerializeField] ChessBoardPrefab _parent;
    public ChessBoardPrefab parent
    {
        get { return _parent; }
        set { _parent = value; }
    }
    [SerializeField] Image image;
    [SerializeField] GameObject selectedImage;
    [SerializeField] ChessPiece _chessPiece;

    // Animation
    [SerializeField] Vector3 movementPerFrame;
    [SerializeField] Vector2 endPosition;
    [SerializeField] float animationTime;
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
    public void StartAnimation(Vector2 startPosition, Vector2 endPosition)
    {
        //Debug.Log($"ChessPiecePrefab: StartAnimation({startPosition}, {endPosition})");
        transform.position = startPosition;
        this.endPosition = endPosition;
        movementPerFrame = (endPosition - startPosition) / ANIMATION_TIME;
        animationTime = 0;
        enabled = true;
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
    public void Initialize(ChessBoardPrefab parent, ChessPiece chessPiece)
    {
        //Debug.Log($"ChessPiecePrefab: Initialize({chessPiece})");
        this.parent = parent;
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
        enabled = false;
    }
    void Start()
    {
        //Debug.Log("ChessPiecePrefab: Start()");
    }
    void Update()
    {
        animationTime += Time.deltaTime;
        if (animationTime >= ANIMATION_TIME)
        {
            // End the animation
            transform.position = endPosition;
            enabled = false;
            parent.OnPieceAnimationEnd(this);
        }
        else
        {
            transform.position += movementPerFrame * Time.deltaTime;
        }
    }
}
