using System.Collections.Generic;
using UnityEngine;
public enum MyEnum
{
    A,
    B,
    C
}
//序列化
[System.Serializable]
public class MyClass
{
    public int age;
    public string name;
}
public struct MyStruct{}
public class Lesson2 : MonoBehaviour
{   
    //私有和保护的变量无法在Inspector面板中显示
    //但可以通过在变量前加上[SerializeField]来显示私有变量
    //序列化
    private int i1;
    protected string str1;
    [SerializeField]
    protected string str2;
    [SerializeField]
    private int i2;

    //公共的可以显示编辑
    public int hp;
    public string myName;
    //公共的也可以通过[HideInInspector]来隐藏
    [HideInInspector]
    public int i3 =50;
    //大部分类可以显示
    public MyEnum myEnum;
    public List<int> myList;
    public GameObject myGameObject;
    //字典,自定义类,结构体无法显示
    public Dictionary<int, string> myDictionary;
    public MyClass myClass;
    public MyStruct myStruct;
    //序列化让自定义类可显示
    public MyClass myClass2;
    //一些辅助特性
    [Header("basic information")]//为变量分组
    public int hp1;
    public bool sex;
    [Header("fight information")]
    public int atk;
    public int def;
    [Space()]//添加显示间隔
    [Tooltip("闪避率")]//为变量添加说明
    public float miss;
    [Range(0,10)]//为变量添加范围
    public int luck;
    [Multiline(5)]//显示多行字符串,默认3行
    public string tips;
    //[TextArea(a,b)]默认显示a行,最多b行,超过b行显示滚动条
    //[ContextMenuItem("显示按钮名","方法名")]为变量绑定快捷方法
    //[ContextMenu("显示测试方法名")]为方法添加特性能在inspector中执行
    public int TestGit;

}
