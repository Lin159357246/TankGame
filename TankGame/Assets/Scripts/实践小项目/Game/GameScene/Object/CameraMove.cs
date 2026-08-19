using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    //摄像机 看向的目标
    public Transform targetPlayer;
    public float H = 10;
    private Vector3 pos;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    //摄像机移动最好在LateUpdate里
    void LateUpdate()
    {
        if (targetPlayer == null)
        {
            return;
        }
        //x 和 z 和玩家一样
        pos.x = targetPlayer.position.x;
        pos.z = targetPlayer.position.z;
        //通过外部调整摄像机 高度
        pos.y = H;
        this.transform.position = pos;

    }
}
