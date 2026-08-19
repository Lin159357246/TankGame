using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterTower : TankBaseObj
{
    //自动选择不用在这里实现 已经挂载了一个 专门旋转的脚本

    //间隔开火
    //应该有一个 间隔时间
    public float fireOffsetTime = 1;
    //记录累加时间的变量 用于 间隔开火判断
    private float nowTime = 0;
    //发射位置  
    public Transform[] shootPos;
    //子弹预设体 关联
    public GameObject bulletObj;
    private void Update()
    {
        //不停的累加时间 并记录下来
        //当时间超过间隔时间时 就开火
        nowTime += Time.deltaTime;
        if(nowTime >= fireOffsetTime)
        {
            Fire();
            //发射后置0 防止一直发射
            nowTime = 0;
        }
    }
    public override void Fire()
    {
        for (int i = 0; i < shootPos.Length; i++)
        {
            //实例化几个子弹
            GameObject obj = Instantiate(bulletObj, shootPos[i].position, shootPos[i].rotation);
            //这里是设置子弹的拥有者 方便之后 进行属性计算
            BulletObj bullet = obj.GetComponent<BulletObj>();
            bullet.SetFather(this);
        }
    }

    public override void Wound(TankBaseObj otherTank)
    {
        //去掉base 目的是让这个固定不动的坦克 可以不被伤害 永远不会死亡
        //base.Wound(otherTank);
    }
}
