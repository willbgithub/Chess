using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum CAPTURE_MODE { NO_CAPTURE, CAPTURE, EXCLUSIVE_CAPTURE };
    public enum TEAM { WHITE, BLACK };
    public enum TAG {
        PROMOTABLE,     // can promote when reaching last rank of board
        NOISY,          // make noise when moving
    };

    public const float ANIMATION_TIME = 0.07f;

    public static List<Vector2Int> Clone(List<Vector2Int> original)
    {
        List<Vector2Int> copy = new List<Vector2Int>();
        for (int i = 0; i < original.Count; i++)
        {
            copy.Add(original[i]);
        }
        return copy;
    }
    public static bool IsValidCoordinate(Vector2Int coordinate)
    {
        return coordinate.x >= 0 && coordinate.x < 8 && coordinate.y >= 0 && coordinate.y < 8;
    }
    public static bool IsValidCoordinate(int x, int y)
    {
        return x >= 0 && x < 8 && y > 0 && y < 8;
    }
    public static string ListToString(List<Move> list)
    {
        if (list.Count == 0)
        {
            return "{}";
        }
        if (list.Count == 1)
        {
            return $"{{{list[0]}}}";
        }
        string msg = "{";
        for (int i = 0; i < list.Count-1; i++)
        {
            msg += $"{list[i]}, ";
        }
        msg += $"{list[list.Count - 1]}}}";
        return msg;
    }

    void Awake()
    {
        if (!Instance.IsUnityNull())
        {
            return;
        }
        Instance = this;
        Debug.Log("GameManager: Awake()");
    }
    void Start()
    {

    }
}
