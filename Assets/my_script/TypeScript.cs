using UnityEngine;
public class TypeScript : MonoBehaviour
{
    private SpriteRenderer lipsRenderer;
    private Sprite defaultSprite;
    public string type_obj;
    public void Start()
    {
        lipsRenderer = GetComponent<SpriteRenderer>();
        defaultSprite = lipsRenderer.sprite;
    }
    
    public void ResetToDefault() 
    {
        lipsRenderer.sprite = defaultSprite;
    }
}
