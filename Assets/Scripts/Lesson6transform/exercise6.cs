using UnityEngine;

public class exercise6 : MonoBehaviour
{   
    //创建一个n层的金字塔
    public int n = 1;
    void Start()
    {
        for(int i = 0; i < n ; i++)
        {   
            Vector3 pos = new Vector3(-0.5f*i,-1*i,0.5f*i);
            for(int j = 0; j < (i+1)*(i+1) ; j++)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.position = pos + new Vector3(j%(i+1),0,-j/(i+1));
            }
        }

    }

    void Update()
    {
        
    }
}
