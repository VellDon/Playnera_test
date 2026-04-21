using UnityEngine;

public class indexLips : MonoBehaviour
{
    
    [Header("ID этой помады (0-5)")]
    public int colorIndex;
    public int Color()
    {
        return colorIndex;
    }
}