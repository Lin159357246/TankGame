using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BeginPanel : BasePanel<BeginPanel>
{
    public CustomGUIButton btnBegin;
    public CustomGUIButton btnSetting;
    public CustomGUIButton btnQuit;
    public CustomGUIButton btnRank;
    // Start is called before the first frame update
    void Start()
    {
        //设置光标锁定 目的是方便控制坦克头部转向 所以 锁定鼠标在窗口内
        //避免鼠标出框 不好控制
        Cursor.lockState = CursorLockMode.Confined;
        //监听一次按钮点击过后要做什么
        btnBegin.clickEvent += () =>
        {
            //切换场景
            SceneManager.LoadScene("GameScene");
        };
        btnSetting.clickEvent += () =>
        {
            //打开设置按钮
            SettingPanel.Instance.ShowPanel();
            //隐藏自己 避免穿透
            HidePanel();
        };
        btnQuit.clickEvent += () =>
        {
            //退出游戏
            Application.Quit();
        };
        btnRank.clickEvent += () =>
        {
            //打开排行榜
            RankPanel.Instance.ShowPanel();
            //避免穿透 隐藏自己
            HidePanel();
        };

    }

}
