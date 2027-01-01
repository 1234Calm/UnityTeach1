using UnityEngine;

public class exercise1 : MonoBehaviour
{   
    public GameObject obj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject tank = Instantiate(obj);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
