using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePanel : BasePanel<GamePanel>
{
    //获取控件 关联场景上的控件对象 
    //得分
    public CustomGUILabel labScore;
    //事件
    public CustomGUILabel labTime;
    //退出按钮
    public CustomGUIButton btnQuit;
    //设置按钮
    public CustomGUIButton btnSetting;
    //血条图
    public CustomGUITexture texHp;
    //血条控件的宽
    public float hpw = 350;
    //用于记录该玩家的当前分数
    [HideInInspector]//隐藏控件显示在面板上
    public int nowScore = 0;
    [HideInInspector]//隐藏控件显示在面板上

    public float nowTime = 0;
    private int time;

    void Start()
    {
        //监听界面上的一些控件操作事件
        btnSetting.clickEvent += () =>
        {
            //打开设置面板
            SettingPanel.Instance.ShowPanel();
            //改变时间缩放值为0 就是时间停止
            Time.timeScale = 0;
        };

        btnQuit.clickEvent += () =>
        {
            //返回我们的游戏界面
            //最好弹一个确认按钮
            QuitPanel.Instance.ShowPanel();

            //改变时间缩放值为0 就是时间停止
            Time.timeScale = 0;
        };

        AddScore(100);
        UpdateHp(100, 30);
    }

    void Update()
    {
        //通过帧间隔时间 进行累加会比较准确
        nowTime += Time.deltaTime;
        //把秒转换为 时 分 秒
        time = (int)nowTime;
        labTime.content.text = "";

        //得到几个小时
        if (time / 3600 > 0)
        {
            labTime.content.text += time / 3600 + "时";
        }
        if (time % 3600 / 60 > 0 || labTime.content.text != "")
        {
            labTime.content.text += time % 3600 / 60 + "分";
        }
        labTime.content.text += time % 60 + "秒";
    }

    /// <summary>
    /// 提供给外部的加分方法
    /// </summary>
    /// <param name="score">传进来的分数</param>
    public void AddScore(int score)
    {
        nowScore += score;
        //更新界面显示
        labScore.content.text = nowScore.ToString();
    }
    /// <summary>
    /// 更新血条的方法
    /// </summary>
    /// <param name="maxHp">血条的最大值</param>
    /// <param name="nowHp">当前血条</param>
    public void UpdateHp(int maxHp,int nowHp)
    {
        texHp.guiPos.width =(float)nowHp/maxHp * hpw;
    }
}
