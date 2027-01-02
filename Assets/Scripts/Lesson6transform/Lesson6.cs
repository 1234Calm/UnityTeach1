using UnityEngine;

public class Lesson6 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //1.Vector3基础
        //表示一个三维坐标
        Vector3 v1 = new Vector3();
        v1.x = 10;
        v1.y = 2;
        v1.z = 100;

        Vector3 v2 = new Vector3(20,30,40);

        //计算
        print(v1+v2);
        print(v1-v2);
        print(v1*10);
        print(v2/2);

        //常用
        print(Vector3.zero);
        //单位方向向量
        print(Vector3.right);//x轴正向
        print(Vector3.left);//x轴负向
        print(Vector3.forward);//z轴正向,一般为对象面朝向
        print(Vector3.back);//背向
        print(Vector3.up);//y正向
        print(Vector3.down);//y负向

        //常用方法
        print(Vector3.Distance(v1,v2));//计算两点间距离

        //2.位置

        //相对世界坐标的位置(inspector面板显示的是相对父对象的位置)
        //this.gameObject.transform 
        print(this.transform.position);
        
        //相对父对象的位置
        print(this.transform.localPosition);

        //改动位置
        this.transform.position = new Vector3(10,this.transform.position.y,10);//改动x,z,保留y

        //对象当前的各个朝向,以面朝向为例
        print(this.transform.forward);

        

    }

    // Update is called once per frame
    void Update()
    {
        //3.位移
        //位移=方向*速度*时间

        
        //自己实现
        //this.transform.position +=  this.transform.forward * 1 * Time.deltaTime;//物体朝自己面朝向以1的速度移动
        //this.transform.position +=  this.transform.right * 1 * Time.deltaTime;//物体朝自己右边以1的速度移动
        //this.transform.position +=  Vector3.right * 1 * Time.deltaTime;//物体朝世界坐标的x正向移动

        //API
        //参数1表示位移,参数2表示相对坐标系(默认自己坐标系)
        this.transform.Translate(Vector3.right * 1 * Time.deltaTime);//朝向自己的右手去动
        this.transform.Translate(Vector3.right * 1 * Time.deltaTime, Space.World);//朝向世界x正向去动
    }
}
