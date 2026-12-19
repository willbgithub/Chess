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
    public void SetColors(Color primaryColor, Color secondaryColor)
    {
        background.color = primaryColor;
        letterLabel.color = secondaryColor;
        numberLabel.color = secondaryColor;
    }
    public void Initialize(int x, int y)
    {
        // Set name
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
