using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitPanel : BasePanel<QuitPanel>
{
    public CustomGUIButton btnQuit;
    public CustomGUIButton btnGoOn;
    public CustomGUIButton btnClose;

    // Start is called before the first frame update
    void Start()
    {

        btnQuit.clickEvent += () =>
        {
            //回到主界面
            SceneManager.LoadScene("BeginScene");
        };
        //继续游戏和叉叉 都是关闭当前面板
        btnGoOn.clickEvent += () =>
        {
            HidePanel();
        };
        btnClose.clickEvent += () =>
        {
            HidePanel();
        };
        //进游戏就隐藏自己
        HidePanel();
    }
    public override void HidePanel()
    {
        base.HidePanel();
        Time.timeScale = 1;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
