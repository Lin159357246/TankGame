using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//加属性的四种类型
public enum E_PropType
{
    Atk,
    Def,
    MaxHp,
    Hp
}

public class PropReward : MonoBehaviour
{
    public E_PropType type = E_PropType.Atk;
    //获取道具后 默认添加的值
    public int changeValue = 2;

    public GameObject GetEff;
    private void OnTriggerEnter(Collider other)
    {
        //玩家才能获取 属性奖励
        if (other.CompareTag("Player"))
        {
            //得到对应的玩家脚本
            PlayerObj player = other.GetComponent<PlayerObj>(); 
            //根据类型来加属性
            switch (type)
            {
                case E_PropType.Atk:
                    player.atk += changeValue;
                    break;
                case E_PropType.Def:
                    player.def += changeValue;
                    break;
                case E_PropType.MaxHp:
                    player.maxHp += changeValue;
                    //更新血条
                    GamePanel.Instance.UpdateHp(player.maxHp,player.Hp);
                    break;
                case E_PropType.Hp:
                    player.Hp  += changeValue;
                    //不能超过血条上限
                    if (player.Hp > player.maxHp)
                    {
                        player.Hp = player.maxHp;
                    }
                    //更新血条
                    GamePanel.Instance.UpdateHp(player.maxHp, player.Hp);
                    break;
            }
            //创建特效
            //播放一个奖励特效
            GameObject eff = Instantiate(GetEff, this.transform.position, this.transform.rotation);
            //设置音效
            //控制 获取音效
            AudioSource audioSource = eff.GetComponent<AudioSource>(); 
            //大小和开启状态
            audioSource.volume = GameDataMgr.Instance.musicData.soundValue;
            audioSource.mute = !GameDataMgr.Instance.musicData.isOpenSound;
            

            Destroy(this.gameObject);
        }
        
    }
}
