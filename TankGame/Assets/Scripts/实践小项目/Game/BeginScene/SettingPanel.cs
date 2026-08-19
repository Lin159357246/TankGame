using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingPanel : BasePanel<SettingPanel>
{
    //1.申明成员变量 关联控件
    public CustomGUISlider sliderMusic;
    public CustomGUISlider sliderSound;

    public CustomGUIToggle togMusic;
    public CustomGUIToggle togSound;

    public CustomGUIButton btnClose;
    void Start()
    {
        //2.监听对应的事件 处理逻辑
        //处理音乐的变化
        //这样写更简便
        sliderMusic.changeValue += (value) => GameDataMgr.Instance.ChangeBkValue(value);
        sliderSound.changeValue += (value) =>
        {
            //处理音效的变化
            GameDataMgr.Instance.ChangeSoundValue(value);
        };
        togMusic.changeValue += (value) =>
        {
            //处理音乐开关
            GameDataMgr.Instance.OpenOrCloseBKMusic(value);
        };
        togSound.changeValue += (value) =>
        {
            //处理音效开关
            GameDataMgr.Instance.OpenOrCloseSound(value);
        };
        btnClose.clickEvent += () =>
        {
            //隐藏自己的 面板
            HidePanel();
            //判断当前所在场景应该如何判断
            //得到当前场景的激活信息 名字
            if(SceneManager.GetActiveScene().name == "BeginScene")
            {
                //让开始面板 重新显示出来
                BeginPanel.Instance.ShowPanel();
            }
            
        };

        HidePanel();
    }


    //根据数据更新面板
    public void UpdatePanelInfo()
    {
        //面板上的信息都是根据音效数据更新的
        MusicData data = GameDataMgr.Instance.musicData;//取出来用

        //设置面板内容
        sliderMusic.nowValue = data.bkValue;
        sliderSound.nowValue = data.soundValue;
        togMusic.isSel = data.isOpenBk;
        togSound.isSel = data.isOpenSound;
    }

    public override void ShowPanel()
    {
        base.ShowPanel();
        //每次显示面板时 顺便把面板上的内容也更新了
        UpdatePanelInfo();
    }
    //重写hidepanel
    public override void HidePanel()
    {
        base.HidePanel();
        Time.timeScale = 1;
    }
}
