using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class Lesson4 : MonoBehaviour
{   
    public GameObject objclone;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        
        //1.成员变量

        //名字
        print(this.gameObject.name);
        this.gameObject.name = "改名后名字";
        print(this.gameObject.name);

        //是否激活
        print(this.gameObject.activeSelf);
        //是否静态
        print(this.gameObject.isStatic);
        //层级
        print(this.gameObject.layer);
        //标签
        print(this.gameObject.tag);
        //transform
        //加不加gameObject均可,gameobject封装过transform
        print(this.gameObject.transform.position);
        
        //2.静态方法

        //创建自带几何体
        //只要得到了一个对象,就可以得到其身上挂在的任何脚本信息 
        //obj.GetComponent
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = "脚本创建的cube";
        
        //查找对象

        //查找单个对象
        //会遍历场景所有对象,效率比较低
        //通过名字和tag查找无法找到失活的对象
        //如果场景中存在多个满足条件的对象,随机找到一个对象
        GameObject obj2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj2.name = "需要查找的对象";

        //通过名字查找
        GameObject obj3 = GameObject.Find("需要查找的对象");
        if(obj3 != null)
        {
            print("查找成功");
        }
        else
        {
            print("查找失败");
        }

        //通过tag查找
        GameObject obj4 = GameObject.FindWithTag("Player");
        if(obj4 != null)
        {
            print("查找成功 "+obj4.name);
        }
        else
        {
            print("查找失败");
        }
        
        //得到特定的单个对象有2种方式
        //通过public从外部面板拖 进行关联
        //通过API去查找

        //查找多个对象
        //找多个对象的API,只能通过tag
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Player");//返回一个数组
        print("找到tag为Player对象的个数为"+objs.Length);

        //其他方法用的比较少,例如Object中的方法FindObjectOfType通过遍历场景上的对象得到是否挂载对应脚本返回对象

        //Unity中的Object不是c#中的object

        //实例化对象(克隆对象)
        //作用是根据一个GameObject对象创建出一个一摸一样的对象
        //可以是场景上的对象,也可以是预设体对象
        GameObject obj5 = GameObject.Instantiate(objclone);//有返回值,可以存
        //以后学了更多可以来操作obj5

        //由于Unity中Object封装了实例化方法
        //如果继承了Mono(Mono继承Obj),可以跳过GameObject直接实例化

        //删除对象的方法
        //如果继承了Mono,同样可以省略
        //GameObject.Destroy(obj5);
        //重载
        GameObject.Destroy(obj5,5);//延迟5秒删除
        //GameObject.Destroy(this);//删除这个脚本,也可以指定脚本
        //注意:Destroy不会立马移除对象,一般会在下一帧移除,相当于加上移除标识,下一帧统一处理.尽量避免卡顿
        //GameObject.DestroyImmediate()可以立马移除,没有特殊需求不用这样写

        //切换场景不移除,切换场景默认移除所有对象
        //如果继承了Mono,同样可以省略
        GameObject.DontDestroyOnLoad(this.gameObject);//一般传自己依附的这个对象

        //3.成员方法

        //创建空物体
        GameObject obj6 = new GameObject();
        GameObject obj7 = new GameObject("代码创建的空物体");
        GameObject obj8 = new GameObject("顺便加脚本的空物体",typeof(Lesson4),typeof(Lesson2));

        //为对象添加脚本
        //继承Mono脚本不能去new,如果想要动态添加继承Mono的脚本在某一个对象上
        //直接使用GameObject提供的方法
        Lesson3 les3 = obj8.AddComponent<Lesson3>();
        //通过返回值可以得到加入的脚本信息进行一些逻辑处理

        //得到脚本的成员方法和继承Mono的类相同

        //标签比较
        this.gameObject.CompareTag("Player");//对象的标签是否为Player

        //设置激活失活
        obj6.SetActive(false);

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
