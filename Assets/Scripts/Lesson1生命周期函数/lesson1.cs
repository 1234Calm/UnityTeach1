using UnityEngine;

public class lesson1 : MonoBehaviour
{   
    //当本类被实例化时，Awake函数会被调用
    virtual protected void Awake()
    {
        
        print("Awake Print");
    }
    //OnEnable会在绑定的对象被激活时调用
    void OnEnable()
    {
        print("OnEnable");
    }
    //第一次帧更新前调用
    private void Start()
    {
        print("Start");
    }
    //进行物理更新,每一个物理帧更新,可通过项目设置的time中修改
    void FixedUpdate()
    {
        print("FixedUpdate");
    }
    //游戏帧更新,游戏核心逻辑更新
    void Update()
    {
        print("Update");
    }
    //一般用来处理摄像机更新相关内容
    //Update与LateUpdate之间 Unity进行了一些处理 处理动画相关的更新
    void LateUpdate()
    {
        print("LateUpdate");
    }
    //当绑定的对象被禁用时调用
    void OnDisable()
    {
        print("OnDisable");
    }
    //当绑定的对象被销毁时调用
    void OnDestroy()
    {
        print("OnDestroy");
    }
}
