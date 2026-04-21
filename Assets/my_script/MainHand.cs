using UnityEngine;// для юнити
using System.Collections.Generic; 
using UnityEngine.InputSystem;// для управления кросс
using DG.Tweening;// анимация
//Основной скрипт управления состоянием
public class MainHand : MonoBehaviour
{
    public static MainHand Instance;
    public List<GameObject> Tools;
    public GameObject central;
    private Vector3 centr;
    private GameObject Tool;// инструмент кисти
    private Vector3 start_hand_position; // стартовая точка руки
    private bool iscapture;//флаг пустой руки
    private bool isFlying;//флаг что рука в анимации
    private bool isDrag; //
    private Vector3 start_tool_position; // стартовая точка для инструмента
    private GameObject selectedObject;// для обьекта который берем
    private Collider2D hit;// обьект
    private Vector3 dragOffset;
    private Vector3 offset;
    private Transform toolParent; // Переменная для хранения "дома" инструмента
    public bool activ;
    public int index_color;
    public GameObject ResetLoof;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
        start_hand_position = transform.position;
        iscapture = false;
        isFlying = false;
        isDrag = false;
        activ = false;
        index_color = -1;
        centr = central.transform.position;
        
        //square = transform.Find("Square");



    }

    // Update is called once per frame
    void Update()
    {
        // если был выбор инструмента нажатием
        if (Pointer.current.press.wasPressedThisFrame && !iscapture && !isFlying)
        {
            hit = Hit();
            if(hit != null)
            {
                selectedObject = hit.gameObject;
                if(selectedObject.name == "loof")
                {
                    Debug.Log("ПОПАЛ В СПОНЖ");
                    ResetState();
                }else if(selectedObject.GetComponent<ToolLipstick>() == null)
                {
                    Choice();              
                }

            }
        //если пользователь нажал и удерживает обьект
        }else if (Pointer.current.press.isPressed && iscapture && !isFlying)
        {
            hit = Hit();
            if (hit != null && (hit.gameObject == this.gameObject || hit.transform.IsChildOf(this.transform)))
            {
                Vector2 screenPos = Pointer.current.position.ReadValue();
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10));
                if (!isDrag)
                {
                    dragOffset = transform.position - worldPos;
                    isDrag = true;
                }
                transform.position = new Vector3(worldPos.x + dragOffset.x, worldPos.y + dragOffset.y, 0);
            }
        // если пользователь отпустил держащий обьект
        } else if (Pointer.current.press.wasReleasedThisFrame && iscapture && !isFlying)
        {
            Transform t_point = Tool.transform.Find("Tip_Point");

            Collider2D[] allHits = Physics2D.OverlapPointAll(t_point.transform.position);
  
            foreach (Collider2D hits in allHits)
            {
                
                if (hits.gameObject == Tool || hits.gameObject == this) continue;

                TypeScript typeScript_hit = hits.gameObject.GetComponent<TypeScript>();
                TypeScript typeScript_tool = Tool.GetComponent<TypeScript>();
                
                if(typeScript_hit != null && typeScript_hit.type_obj == typeScript_tool.type_obj)
                {
                    isFlying = true;
                    Animation_return(hits);
                }else {

                }
                
                
            }
        }
    }
    // анимация для крема и помады
    private void Animation_lips_cream()
    {
        activ = true;
        Tool = selectedObject;
        // сохранили начальную точку инструмента и руки
        start_tool_position = selectedObject.transform.position;
        //start_position = transform.position;
        //берем вектор смещения
        Transform handle = selectedObject.transform.Find("handle_point");
        Transform grip = transform.Find("grip_point");
        Vector3 MoveVector = handle.transform.position - grip.transform.position;
        transform.DOKill();
        isFlying = true;
        toolParent = selectedObject.transform.parent;
        Sequence s = DOTween.Sequence();
        s.Append(transform.DOMove(transform.position + MoveVector, 0.5f).SetEase(Ease.OutQuad));
        s.AppendCallback(() => {
            Tool.transform.SetParent(this.transform);
        });
        
        s.Append(selectedObject.transform.DORotate(new Vector3(0, 0, 45f), 0.2f).SetEase(Ease.OutQuad));
        s.Append(transform.DOMove(centr, 0.5f).SetEase(Ease.InOutQuad));
        s.OnComplete(() =>
        {
            isFlying = false;
            iscapture = true;
        });
    }
    //анимация пудра и тени
    private void Animation_shadow_powder(int flag)
    {
        activ = true;
        //выбрал инструмент по флагу
        Tool = Tools[flag];
        start_tool_position = Tool.transform.position;
        // высчитываем вектор смещения для взятия обьекта
        Transform handle = Tool.transform.Find("handle_point");
        Transform grip = transform.Find("grip_point");
        Vector3 MoveVector = handle.transform.position - grip.transform.position;
        transform.DOKill(); // Остановить текущее движение, если оно есть
        // рука движется к инструменту
        isFlying = true;
        toolParent = Tool.transform.parent;
        
        
        // взять в очередь все анимации
        Sequence s = DOTween.Sequence();
        s.Append(transform.DOMove(transform.position + MoveVector, 0.5f).SetEase(Ease.OutQuad));
        
        s.AppendCallback(() =>
        {
            Tool.transform.SetParent(this.transform);
        });
        s.Append(Tool.transform.DORotate(new Vector3(0, 0, 45f), 0.2f).SetEase(Ease.OutQuad));
        s.AppendCallback(() =>
        {
            Transform tPoint = Tool.transform.Find("Tip_Point");
            offset = tPoint.transform.position - transform.position;
            transform.DOMove(selectedObject.transform.position - offset, 0.5f).SetEase(Ease.OutQuad);
        });
        s.Append(transform.DORotate(new Vector3(0, 0, 5), 0.2f).SetEase(Ease.InOutQuad));
        s.Append(transform.DORotate(new Vector3(0, 0, -10), 0.2f).SetEase(Ease.InOutQuad));
        s.AppendCallback(() =>
        {
            ColorBrushOn();
        });
        s.Append(transform.DORotate(new Vector3(0, 0, 5), 0.2f).SetEase(Ease.InOutQuad));
        s.Append(transform.DORotate(new Vector3(0, 0, -10), 0.2f).SetEase(Ease.InOutQuad));
        s.Append(transform.DOMove(centr, 0.5f).SetEase(Ease.InOutQuad));
        s.OnComplete(() =>
        {
            isFlying = false;
            iscapture = true;    
        });
    }
    //пускаем луч возвращаем обьект
    public Collider2D Hit()
    {
        Vector2 screenPos = Pointer.current.position.ReadValue();
        Vector2 worldPoint = Camera.main.ScreenToWorldPoint(screenPos);
        Collider2D hit = Physics2D.OverlapPoint(worldPoint);
        return hit;
    }
    private void Choice()//выбор анимаций для разных обьектов
    {
        //start_tool_position = selectedObject.transform.position;
        if (selectedObject.GetComponent<ToolBrush>())/// если это палетки 
        {
            ToolBrush script = selectedObject.GetComponent<ToolBrush>();
            index_color = script.Color();
            Animation_shadow_powder(script.Tool_brush());
        }
        else //Если это помады или крем
        {
            if(selectedObject.name == "cream" || selectedObject.GetComponent<indexLips>())
            {
                
                indexLips inLip = selectedObject.GetComponent<indexLips>();
                index_color = inLip.Color();
                Animation_lips_cream();
            }
            
        }
    }
    private void Animation_return(Collider2D hits)
    {
        activ = true;
        float shift = 0.2f; //сдвиг
        float duration = 0.2f; // Скорость движения
        Transform tPoint = Tool.transform.Find("Tip_Point");
        Vector3 mov = tPoint.transform.position - transform.position;

        Sequence scrub = DOTween.Sequence();
        scrub.Append(transform.DOMove(hits.gameObject.transform.position - mov, 0.2f).SetEase(Ease.InOutQuad));
        scrub.Append(transform.DOMoveX(transform.position.x - shift, duration).SetEase(Ease.InOutQuad));
        scrub.Append(transform.DOMoveX(transform.position.x + (shift * 2), duration).SetEase(Ease.InOutQuad));
        scrub.AppendCallback(() =>
        {
            if (hits.gameObject.GetComponent<ToolLips>())
            {
                ToolLips tolLip = hits.gameObject.GetComponent<ToolLips>();
                tolLip.ChangeColor(index_color);
            }
            else if(hits.gameObject.GetComponent<ToolCream>())
            {
                ToolCream tolLip = hits.gameObject.GetComponent<ToolCream>();
                tolLip.ChangeColor(index_color);
            }
        });
        scrub.Append(transform.DOMoveX(transform.position.x - shift, duration).SetEase(Ease.InOutQuad));
        scrub.Append(transform.DOMoveX(transform.position.x + (shift * 2), duration).SetEase(Ease.InOutQuad));
  
        scrub.Append(transform.DOMove(start_tool_position - (Tool.transform.position - transform.position), 0.5f).SetEase(Ease.InOutQuad));
        scrub.Append(Tool.transform.DORotate(Vector3.zero, 0.2f).SetEase(Ease.OutQuad));
        scrub.AppendCallback(() =>
        {
            Tool.transform.SetParent(toolParent, true);
            Tool.transform.position = start_tool_position;
            
            if(Tool.GetComponent<SquareColor>() != null)
            {
                ColorBrushOf();
            }
        });
        scrub.Append(transform.DOMove(start_hand_position, 0.5f).SetEase(Ease.OutQuad));
        scrub.OnComplete(() =>
        {
            //снимаем флаги
            isFlying = false;
            iscapture = false;
            activ = false;
            isDrag = false;
        });

    }
    private void ColorBrushOn()
    {
        SpriteRenderer sqRend = selectedObject.GetComponent<SpriteRenderer>();
        Color newColor = sqRend.color;
        Debug.Log($"C O L O R {newColor}");
        SquareColor square = Tool.GetComponent<SquareColor>();
        square.ColorOn(newColor);
    }
    private void ColorBrushOf()
    {
        SquareColor square = Tool.GetComponent<SquareColor>();
        square.ColorOf();
    }

    private void ResetState()
    {
        Debug.Log("Достаю скрипт");
        var Res = ResetLoof.GetComponent<ResetMake>();
        if(Res)
        {
            Debug.Log("запускаю скрипт");
            Res.Reset();
        }
        else
        {
            Debug.Log("Отсутствует скрипт ");
        }
    }
}

