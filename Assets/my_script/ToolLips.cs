using UnityEngine;

public class ToolLips : MonoBehaviour
{
    public Sprite[] allLipColors;
    private SpriteRenderer lipsRenderer;
    private Sprite defaultSprite;
    void Awake() 
    {
        // В самом начале игры запоминаем, что было нарисовано в PSD
        lipsRenderer = GetComponent<SpriteRenderer>();
        defaultSprite = lipsRenderer.sprite;
        
    }
        // Метод для покраски
    public void ChangeColor(int index) 
    {
        Debug.Log("ДОЛЖНА БЫДА ПЕРЕКРАСИТЬСЯ");
        if (index >= 0 && index < allLipColors.Length) {
            lipsRenderer.sprite = allLipColors[index];
        }
    }

}
