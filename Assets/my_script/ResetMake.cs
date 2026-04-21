using UnityEngine;

public class ResetMake : MonoBehaviour
{
    public GameObject[] target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Reset()
    {
        foreach(GameObject obj in target)
        {
            if(obj.name == "acne")
            {
                var scrip = obj.GetComponent<ToolCream>();
                if (scrip)
                {
                    scrip.Reset();
                }
            }
            else
            {
                var scrip = obj.GetComponent<TypeScript>();
                if(scrip)
                {
                    scrip.ResetToDefault();
                }
            }

        }
    }

}