using UnityEngine;

public class SquareColor : MonoBehaviour
{
    public GameObject square;
    private SpriteRenderer spRend;
    private Color pickedColor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        square.SetActive(false);
        spRend = square.transform.GetComponent<SpriteRenderer>();
        pickedColor = spRend.color;
    }

    // Update is called once per frame
    public void ColorOn(Color pickedColor)
    {
        Debug.Log("Зашел в перекрас");
        spRend.color = pickedColor;
        Debug.Log($"Зашел в перекрас {pickedColor}");
        square.SetActive(true);

    }
    public void ColorOf()
    {
        Debug.Log("E X I T");
        square.SetActive(false);
    }
}
