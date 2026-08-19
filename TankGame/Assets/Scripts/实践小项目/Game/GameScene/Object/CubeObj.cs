using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeObj : MonoBehaviour
{
    //奖励特效预设体
    public GameObject[] rewardObjs;
    //死亡特效预设体
    public GameObject deadEff; 
    private void OnTriggerEnter(Collider other)
    {
        //1.被Player的子弹打中 应该销毁
        //不用在这里写 只需要把箱子标签 改成Cube 子弹逻辑当中已经处理过 打中Cube销毁

        //2.子弹打中自己 应该处理 随机创建奖励的逻辑
        //随机一个数来 获取奖励
        int rangInt = Random.Range(0, 100);
        //百分之五十的几率 创建一个奖励
        if (rangInt < 50  )
        {
            //随机创建一个奖励预设体 在当前位置
            rangInt = Random.Range(0,rewardObjs.Length);
            //创建奖励 并放在当前箱子所在位置即可
            Instantiate(rewardObjs[rangInt],this.transform.position,this.transform.rotation);
        }
        
        //创建特效预设体
        GameObject effObj = Instantiate(deadEff, this.transform.position, this.transform.rotation);
        //控制音效
        AudioSource audioS = effObj.GetComponent<AudioSource>();
        //设置大小
        audioS.volume = GameDataMgr.Instance.musicData.soundValue;
        //设置是否开启
        audioS.mute = !GameDataMgr.Instance.musicData.isOpenSound;
        Destroy(this.gameObject);


    }
}
