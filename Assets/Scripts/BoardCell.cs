using TMPro;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class BoardCell : MonoBehaviour
{
    [SerializeField] Image background;
    [SerializeField] Image dot;
    [SerializeField] TMP_Text numberLabel;
    [SerializeField] TMP_Text letterLabel;
    [SerializeField] Color darkSquareColor;
    [SerializeField] Color lightSquareColor;

    // Data
    [SerializeField] ChessGame _parent;
    public ChessGame parent
    {
        get { return _parent; }
        set { _parent = value; }
    }
    [SerializeField] Vector2Int _coordinate;
    public Vector2Int coordinate
    {
        get { return _coordinate; }
        set 
        {
            //Debug.Log($"BoardCell: SetCoordinate({value})");
            _coordinate = value;

            // Set color
            if ((value.x+value.y) % 2 == 0)
            {
                background.color = lightSquareColor;
                numberLabel.color = darkSquareColor;
                letterLabel.color = darkSquareColor;
                dot.color = darkSquareColor;
            }
            else
            {
                background.color = darkSquareColor;
                numberLabel.color = lightSquareColor;
                letterLabel.color = lightSquareColor;
                dot.color = lightSquareColor;
            }

            name = $"({value.x}, {value.y})";

            // Set labels
            if (value.x == 0)
            {
                numberLabel.text = value.y.ToString();
            }
            else
            {
                numberLabel.text = "";
            }
            if (value.y == 0)
            {
                letterLabel.text = ((char)(value.x + 'a')).ToString();
            }
            else
            {
                letterLabel.text = "";
            }
        }
    }
    [SerializeField] ChessPieceObject _chessPieceObject;
    public ChessPieceObject chessPieceObject
    {
        get { return _chessPieceObject;}
        set
        {
            _chessPieceObject = value;
        }
    }
    [SerializeField] MoveData _assignedMove;
    public MoveData assignedMove
    {
        get { return _assignedMove; }
        set
        {
            _assignedMove = value;
            SetDot(!value.IsUnityNull());
        }
    }

    // Functions
    public void SetDot(bool dot)
    {
        this.dot.gameObject.SetActive(dot);
    }
    public override string ToString()
    {
        return _coordinate.ToString();
    }

    public void OnPointerClick()
    {
        parent.OnBoardCellPointerClick(this);
    }

    // Built-in
    void Awake()
    {
        //Debug.Log("BoardCell: Awake()");
    }
    void Start()
    {
        //Debug.Log("BoardCell: Start()");
        SetDot(false);
    }
    void Update()
    {

    }
}
