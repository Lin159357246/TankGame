using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TankBaseObj : MonoBehaviour
{
    //攻击力 防御力 最大血量相关
    public int atk;
    public int def;
    public int maxHp = 100;
    public int Hp = 100;
    //移动，旋转相关
    public float moveSpeed = 10;
    public float roundSpeed = 200;
    public float headRoundSpeed = 1000;

    //所有坦克都有炮台
    public Transform tankHead;

    //死亡特效 关联对应预设体 死亡的时候 动态创建出来 设置位置即可
    public GameObject deadEff;

    //开火的抽象方法 子类重写开火行为即可 不需要方法体
    public abstract void Fire();

    //受伤方法
    /// <summary>
    /// 我被别人攻击 造成自己受伤
    /// </summary>
    /// <param name="otherTank">其他坦克</param>
    public virtual void Wound(TankBaseObj otherTank)
    {
        int damage = otherTank.atk - this.def;
        //伤害小于0 无事发生
        if (damage <= 0)
        {
            return;
        }
        //如果伤害大于0 减血
        this.Hp = Hp - damage;
        //判断如果 血量 <=0 就该死亡
        if (this.Hp < 0)
        {
            //死亡
            this.Hp = 0;
            this.Dead();
        }
    }
    /// <summary>
    /// 死亡行为 当自己血量<=0时 就应该死亡
    /// </summary>
    public virtual void Dead()
    {
        //对象死亡 无非就是在场景上移除该对象
        Destroy(this.gameObject);
        //死亡的时候 可能所有坦克 对象 都应该播放特效
        if (this.deadEff != null)
        {
            //实例化对象时 顺便把位置和角度 都一起设置
            GameObject effObj = Instantiate(deadEff,this.transform.position,this.transform.rotation);
            //由于该特效对象身上 直接关联了音效 所以我们可以在此处 把音效播放相关也控制了
            AudioSource audioSource = effObj.GetComponent<AudioSource>();
            //根据音乐设置 音效 大小 和是否播放
            //设置音效大小
            audioSource.volume = GameDataMgr.Instance.musicData.soundValue;
            //音效是否播放
            audioSource.mute = !GameDataMgr.Instance.musicData.isOpenSound;
            //避免没有勾选 PlayOnAwake 
            audioSource.Play();
        }
    }
}
