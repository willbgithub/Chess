using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class BoardCell : MonoBehaviour
{
    [SerializeField] Image background;
    [SerializeField] TMP_Text numberLabel;
    [SerializeField] TMP_Text letterLabel;
    [SerializeField] Color darkSquareColor;
    [SerializeField] Color lightSquareColor;

    // Data
    [SerializeField] Vector2Int _coordinate;
    public Vector2Int coordinate
    {
        get { return _coordinate; }
        set 
        {
            Debug.Log($"BoardCell: SetCoordinate({value})");
            _coordinate = value;

            // Set color
            if ((value.x+value.y) % 2 == 0)
            {
                background.color = lightSquareColor;
                numberLabel.color = darkSquareColor;
                letterLabel.color = darkSquareColor;
            }
            else
            {
                background.color = darkSquareColor;
                numberLabel.color = lightSquareColor;
                letterLabel.color = lightSquareColor;
            }

            name = (value.x + 8 * value.y).ToString();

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
    [SerializeField] ChessPiece _chessPiece;
    public ChessPiece chessPiece
    {
        get { return _chessPiece;}
        set
        {
            _chessPiece = value;
        }
    }

    // Built-in
    void Awake()
    {
        //Debug.Log("BoardCell: Awake()");
    }
    void Start()
    {
        //Debug.Log("BoardCell: Start()");
    }
    void Update()
    {

    }
}
