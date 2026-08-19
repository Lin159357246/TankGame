using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

/// <summary>
/// 游戏数据管理类 是一个单例模式对象
/// </summary>
public class GameDataMgr
{
    //没有继承mono 可以new一个
    private static GameDataMgr instance = new GameDataMgr();
    public static GameDataMgr Instance {  get =>instance;  }

    //音效数据对象
    public MusicData musicData;

    //排行榜数据对象
    public RankList rankData;

    private GameDataMgr()
    {
        //可以去初始化 游戏数据
        musicData = PlayerPrefsDataManager.Instance.LoadData(typeof(MusicData),"Music") as MusicData;
        //如果第一次进入游戏 没有音效数据 那么所有的数据要么是false要么是0
        if(!musicData.notFirst )
        {
            musicData.notFirst = true;
            musicData.isOpenBk = true;
            musicData.isOpenSound = true;
            musicData.bkValue = 1;
            musicData.soundValue = 1;
            PlayerPrefsDataManager.Instance.SaveData(musicData,"Music");
        }

        //初始化 读取 排行榜数据
        rankData = PlayerPrefsDataManager.Instance.LoadData(typeof(RankList), "Rank") as RankList;



    }

    //提供一些API给外部 方便数据的改变和存储
        
    //提供一个 在排行榜中添加数据的方法
    public void AddRankInfo(string name ,int score,float time)
    {
        rankData.list.Add(new RankInfo(name,score,time));
        //排序
        rankData.list.Sort((a,b) =>a.time < b.time ? -1 : 1);
        //排序过后 移除十条以外的数据
        //从尾部往前遍历 移除每一条
        for (int i = rankData.list.Count - 1; i >= 10; i--)
        {
            rankData.list.RemoveAt(i);
        }
        //存储
        PlayerPrefsDataManager.Instance.SaveData(rankData, "Rank");
    }


    //开启或关闭背景音乐
    public void OpenOrCloseBKMusic(bool isOpen)
    {
        musicData.isOpenBk = isOpen;
        //在这里控制场景上的音乐开关
        BkMusic.Instance.ChangeOpen(isOpen);

        //存储改变后的数据
        PlayerPrefsDataManager.Instance.SaveData(musicData,"Music");
    }
    //开启或关闭背景音效
    public void OpenOrCloseSound(bool isOpen)
    {
        musicData.isOpenSound = isOpen;
        //存储改变后的数据
        PlayerPrefsDataManager.Instance.SaveData(musicData, "Music");
    }    
    //改变背景音乐大小
    public void ChangeBkValue(float value)
    {
        musicData.bkValue = value;
        //在这里控制场景上的音乐大小
        BkMusic.Instance.ChangeValue(value);

        //存储改变后的数据
        PlayerPrefsDataManager.Instance.SaveData(musicData, "Music");
    }
    //改变背景音效大小
    public void ChangeSoundValue(float value)
    {
        musicData.soundValue = value;

        //存储改变后的数据
        PlayerPrefsDataManager.Instance.SaveData(musicData, "Music");
    }


}
