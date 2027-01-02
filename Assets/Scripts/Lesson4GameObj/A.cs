using UnityEngine;

public class A : MonoBehaviour
{   
    public enum E_controlB
    {
        changeName,//改名
        ActiveFalse,//失活
        DelayDis,//延迟删除
        Dis,//删除
    }
    public E_controlB type = E_controlB.changeName;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        //让B对象上的脚本B失活
        GameObject obj = GameObject.Find("B");
        if(obj != null)
        {
            obj.GetComponent<B>().enabled = false;
        }
        
        //B对象改名,失活,立即删除,延迟删除
        switch (type)
        {
            case E_controlB.changeName:
                obj.name = "给你改个名";
                break;
            case E_controlB.ActiveFalse:
                obj.SetActive(false);
                break;
            case E_controlB.DelayDis:
                Destroy(obj,5);
                break;
            case E_controlB.Dis:
                Destroy(obj);
                break;
        }
    }
        // Update is called once per frame
        void Update()
    {
        
    }
}
