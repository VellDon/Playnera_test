using UnityEngine;

public class MainMenu : MonoBehaviour
{
    // Это пустые слоты, куда мы перетащим объекты в Unity
    public GameObject CanvasExit;
    public GameObject CanvasStart;    
    public GameObject CanvasReturn;
    public GameObject CanvasBack;
    public GameObject gameContent;  // Ссылка на объект с игрой  
    private GameObject spawnedGame;
    // Эта функция сработает при нажатии на Старт
    public void ClickStart()
    {
        CanvasExit.SetActive(false); // Прячем меню
        CanvasStart.SetActive(false);
        CanvasBack.SetActive(false);
        CanvasReturn.SetActive(true);

        spawnedGame = Instantiate(gameContent);
    }
    public void Exit()
    {
        gameContent.SetActive(false); // Прячем игру
        CanvasReturn.SetActive(false);
        CanvasExit.SetActive(true); // Прячем меню
        CanvasStart.SetActive(true);
        CanvasBack.SetActive(true);
    }
    // Эта функция сработает при нажатии на Выход
    public void ClickExit()
    {
        Destroy(spawnedGame);
        Application.Quit(); // Закрыть игру
    }

}

