using UnityEngine;
using UnityEngine.UI;

public class BoardCell : MonoBehaviour
{
    [SerializeField] Image background;
    [SerializeField] Color darkSquareColor;
    [SerializeField] Color lightSquareColor;

    // Data
    [SerializeField] Vector2Int coordinate;

    public void Initialize()
    {

    }

    // Built-in
    void Awake()
    {
        Debug.Log("BoardCell: Awake()");
    }
    void Start()
    {
        Debug.Log("BoardCell: Start()");
    }
    void Update()
    {

    }
}
