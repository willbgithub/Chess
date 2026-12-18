using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public enum TEAM { WHITE, BLACK };

    public static bool IsValidCoordinate(Vector2Int coordinate)
    {
        bool valid = coordinate.x >= 0 && coordinate.x < 8 && coordinate.y >= 0 && coordinate.y < 8;
        //Debug.Log($"IsValidCoordinate({coordinate}) -> {valid}");
        return valid;
    }
}
