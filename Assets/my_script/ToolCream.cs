using UnityEngine;

public class ToolCream : MonoBehaviour
{
    private bool Flag_activ;
    public GameObject akne;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Flag_activ = false;
        akne.SetActive(false);
    }
    public void ChangeColor(int N)
    {
        if (N == 99)
        {
            if (!Flag_activ)
            {
                akne.SetActive(true);
                Flag_activ = true;
            }
            else
            {
                akne.SetActive(false);
                Flag_activ = false;
            }
        }
    }
    public void Reset()
    {
        Flag_activ = false;
        akne.SetActive(false);
    }

  
}
