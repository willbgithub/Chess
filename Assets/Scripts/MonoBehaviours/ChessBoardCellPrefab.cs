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
    void Initialize(int x, int y)
    {
        // Set name
        name = $"({x}, {y})";

        // Set labels
        if (x == 0)
        {
            numberLabel.text = y.ToString();
        }
        else
        {
            numberLabel.text = "";
        }
        if (y == 0)
        {
            numberLabel.text = ((char)(x + 'a')).ToString();
        }
        else
        {
            numberLabel.text = "";
        }
    }
    void Awake()
    {
        Debug.Log("ChessBoardCellPrefab: Awake()");
    }
    void Start()
    {
        Debug.Log("ChessBoardCellPrefab: Start()");
    }
    void Update()
    {
        
    }
}
