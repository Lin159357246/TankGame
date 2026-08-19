using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BkMusic : MonoBehaviour
{
    private static BkMusic instance;
    public static BkMusic Instance => instance;

    private AudioSource audioSource;

    void Awake()
    {
        //初始化单例模式对象
        instance = this;
        //得到自己依附的游戏对象上 挂载的 音乐脚本
        audioSource = GetComponent<AudioSource>();
        //初始化时	把大小和开关	根据数据	进行设置
        ChangeValue(GameDataMgr.Instance.musicData.bkValue);
        ChangeOpen(GameDataMgr.Instance.musicData.isOpenBk);
    }
    /// <summary>
    /// 改变背景音乐大小
    /// </summary>
    /// <param name="value"></param>
    public void ChangeValue(float value)
    {
        audioSource.volume = value;
    }
    /// <summary>
    /// 是否开启背景音乐
    /// </summary>
    /// <param name="isopen"></param>
    public void ChangeOpen(bool isopen)
    {
        //如果开启就是不静音
        audioSource.mute = !isopen;
    }
}
