using UnityEngine;

public class GetMyColor : MonoBehaviour
{
    void Awake()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        
        if (sr.sprite != null)
        {
            // Получаем текстуру
            Texture2D tex = sr.sprite.texture;
            
            // Находим центр спрайта в координатах текстуры
            // (Учитываем Rect, если это атлас или обрезанный спрайт)
            Rect r = sr.sprite.textureRect;
            int x = (int)(r.x + r.width / 2);
            int y = (int)(r.y + r.height / 2);

            // Берем цвет пикселя
            Color pixelColor = tex.GetPixel(x, y);

            // Записываем этот цвет в стандартную переменную Color рендерера
            sr.color = pixelColor;
        }
    }
}

