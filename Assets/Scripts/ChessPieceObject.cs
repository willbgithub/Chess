using UnityEngine;
using UnityEngine.UI;

public class ChessPieceObject : MonoBehaviour
{
    public enum TEAM { WHITE, BLACK };

    ChessPiece chessPiece;
    TEAM team;
    Vector2Int coordinate;

    [SerializeField] Image sprite;

    public void Initialize(ChessPiece chessPiece, TEAM team, Vector2Int coordinate)
    {
        Debug.Log($"ChessPieceObject: Initialize({chessPiece}, {team}, {coordinate})");
        this.chessPiece = chessPiece;
        this.team = team;
        this.coordinate = coordinate;

        if (team == TEAM.WHITE)
        {
            sprite.sprite = chessPiece.whiteSprite;
        }
        else
        {
            sprite.sprite = chessPiece.blackSprite;
        }
    }

    void Awake()
    {
        Debug.Log("ChessPieceObject: Awake()");
    }
    void Start()
    {
        Debug.Log("ChessPieceObject: Start()");
    }
    void Update()
    {
        
    }
}
