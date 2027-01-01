using UnityEngine;

public class A : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        //让B对象上的脚本B失活
        GameObject obj = GameObject.Find("B");
        obj.GetComponent<B>().enabled = false;
        //B对象改名,失活,立即删除,延迟删除
        obj.name = "给你改个名";
        obj.SetActive(false);
        Destroy(obj,5);
        Destroy(obj);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
