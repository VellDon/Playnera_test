using UnityEngine;

public class ToolLipstick : MonoBehaviour
{
    public string type_obj;
    public Sprite normalSprite;
    public Sprite activSprite;
    public GameObject lipstick;
    private SpriteRenderer spriterender;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        spriterender = GetComponent<SpriteRenderer>();
    }

    public void OnClick()
    {    
        spriterender.sprite = activSprite;
        lipstick.SetActive(true);
    }
    public void ResetButton()
    {
        spriterender.sprite = normalSprite;
        lipstick.SetActive(false);
    }
    void Update()
    {
        
    }
}
