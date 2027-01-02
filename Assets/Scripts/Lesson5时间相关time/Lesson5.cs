using UnityEngine;

public class Lesson5 : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        
        //1.时间缩放比例

        Time.timeScale = 1.2f;//默认流速为1,范围为>0.流速为几就是几倍速

        //2.帧间隔时间(主要用来计算位移)
        //单位为秒
        //位移=时间*速度
        //选择不同种类的帧间隔可以实现不同的特殊效果,例如场景物件使用受scale影响的时间,人物使用不受影响的.

        //受scale影响
        //print("受到影响的帧间隔: "+Time.deltaTime);
        //不受scale影响
        //print("不受影响的帧间隔: "+Time.unscaledDeltaTime);
        

        //3.游戏开始到现在的时间
        //主要用来在单机游戏中计时

        //受scale影响
        //print("受scale影响的游戏从开始到现在的时间: "+Time.time);
        //不受scale影响
        //print("不受scale影响的游戏从开始到现在的时间: "+Time.unscaledTime);

        //5.帧数(帧同步相关应用)
        //从开始到现在游戏进行的帧数
        //print(Time.frameCount);

    }
    //4.物理帧更新
    private void FixedUpdate()
    {
        //受到scale影响的
        print(Time.fixedDeltaTime);
        //不受scale影响
        print(Time.fixedUnscaledDeltaTime);
    }
}
