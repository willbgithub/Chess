using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ChessBoardCellPrefab : MonoBehaviour
{
    [SerializeField] Image background;
    [SerializeField] GameObject dot;
    [SerializeField] TMP_Text letterLabel;
    [SerializeField] TMP_Text numberLabel;
    [SerializeField] ChessPiecePrefab _chessPiece;
    public ChessPiecePrefab chessPiece
    {
        get { return _chessPiece; }
        set
        {
            _chessPiece = value;
            if (value.IsUnityNull())
            {
                return;
            }
            value.transform.SetParent(transform);
            value.transform.SetSiblingIndex(0);
            value.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
        }
    }
    [SerializeField] Move _assignedMove;
    public Move assignedMove
    {
        get { return _assignedMove; }
        set
        {
            _assignedMove = value;
            dot.SetActive(!value.IsUnityNull());
        }
    }
    [SerializeField] ChessBoardPrefab _parent;
    public ChessBoardPrefab parent
    {
        get { return _parent; }
        set { _parent = value; }
    }

    public void OnPointerClick()
    {
        parent.OnChessBoardCellClick(this);
    }
    public void SetColors(Color primaryColor, Color secondaryColor)
    {
        background.color = primaryColor;
        letterLabel.color = secondaryColor;
        numberLabel.color = secondaryColor;
    }
    public void Initialize(ChessBoardPrefab parent, int x, int y)
    {
        this.parent = parent;
        name = $"({x}, {y})";

        // Set labels
        if (x == 0)
        {
            numberLabel.text = $"{y+1}";
        }
        else
        {
            numberLabel.text = "";
        }
        if (y == 0)
        {
            letterLabel.text = ((char)(x + 'a')).ToString();
        }
        else
        {
            letterLabel.text = "";
        }

        assignedMove = null;
    }
    void Awake()
    {
        //Debug.Log("ChessBoardCellPrefab: Awake()");
    }
    void Start()
    {
        //Debug.Log("ChessBoardCellPrefab: Start()");
    }
    void Update()
    {
        
    }
}
