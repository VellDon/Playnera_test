using UnityEngine;
using System.Collections.Generic; // Позволяет создавать Списки (List), чтобы хранить пачку кнопок
using UnityEngine.InputSystem;
public class ToolManager : MonoBehaviour
{
    public List<ToolLipstick> allButtons;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnButton(allButtons[0]);
    }

    // Update is called once per frame
    void Update()
    {
        if (Pointer.current.press.wasPressedThisFrame && !MainHand.Instance.activ)
        {
            Vector2 screenPos = Pointer.current.position.ReadValue();
            // 3. Пересчитываем пиксели экрана в координаты игрового 2D мира
            // Метод ScreenToWorldPoint берет "стекло" телефона и находит точку в пространстве игры
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(screenPos);
            // 4. "Щупаем" пространство: есть ли в этой точке 2D-коллайдер?
            // Метод OverlapPoint возвращает данные о столкновении (hit)
            Collider2D hit = Physics2D.OverlapPoint(worldPoint);
            if (hit)
            {
                // 4. Пытаемся взять скрипт ToolButton с того, во что попали
                GameObject selectedObject = hit.gameObject;
                ToolLipstick clickedBtn = selectedObject.GetComponent<ToolLipstick>();
                if (clickedBtn)
                {
                    OnButton(clickedBtn);
                }
            }
        }
    }
    public void OnButton(ToolLipstick ClickedButton)
    {
        foreach(var btn in allButtons)
        {
            if (btn == ClickedButton){
                btn.OnClick();
            } else
            {
                btn.ResetButton();
            }
        }
    }
}
