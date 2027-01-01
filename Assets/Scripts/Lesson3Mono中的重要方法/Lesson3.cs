using System;
using Unity.VisualScripting;
using UnityEngine;

public class Lesson3 : MonoBehaviour
{   
    public Lesson3 otherLesson3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        //打印自己的信息
        print(this.transform.position);
        //也可以打印别人的信息
        print(otherLesson3.gameObject.name);

        //方法
        //获取其他脚本对象
        Lesson3Test t = this.GetComponent("Lesson3Test") as Lesson3Test;
        print(t);

        t=this.GetComponent<Lesson3Test>();
        print(t);
        //只要能得到场景中别的对象或依附的脚本
        //那么可以获取到它的所有信息

        //得到挂载的多个脚本
        //一般不会挂多个脚本
        Lesson3[] array = this.GetComponents<Lesson3>();
        
        //得到子类或父类挂载的脚本(默认也会找自己身上是否挂载脚本)
        //获取子类脚本参数默认是false,意思是如果子类失活就不会找
        //t= GetComponentInChildren<>(参数);
        //t= GetComponentInParent<>();
        //同样可以加s得多个

        //尝试获取脚本
        if(this.TryGetComponent<Lesson3Test>(out t))
        {
            //逻辑处理
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
