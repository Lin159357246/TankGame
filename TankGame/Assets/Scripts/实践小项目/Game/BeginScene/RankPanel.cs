using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RankPanel : BasePanel<RankPanel>
{
    //关联public的控件对象
    public CustomGUIButton btnClose;

    //因为控件较多 拖的话工作量太大 通过代码找
    private List<CustomGUILabel> labPM = new List<CustomGUILabel>();
    private List<CustomGUILabel> labName = new List<CustomGUILabel>();
    private List<CustomGUILabel> labScore = new List<CustomGUILabel>();
    private List<CustomGUILabel> labTime = new List<CustomGUILabel>();

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 1; i <= 10; i++)
        {
            //小知识运用 找子对象的子对象 知道名字的情况下 斜杠的形式来区分子的关系
            labName.Add(this.transform.Find("Name/labName" + i).GetComponent<CustomGUILabel>());
            labScore.Add(this.transform.Find("Score/labScore" + i).GetComponent<CustomGUILabel>());
            labTime.Add(this.transform.Find("Time/labTime" + i).GetComponent<CustomGUILabel>());
        }

        //监听事件 处理逻辑   
        btnClose.clickEvent += () =>
        {
            HidePanel();
            BeginPanel.Instance.ShowPanel();
        };
        //加入的测试代码	看看数据添加成功与否
        //GameDataMgr.Instance.AddRankInfo("测试数据", 100, 8432);

        HidePanel();
    }

    public override void ShowPanel()
    {
        base.ShowPanel();
        UpdatePanelInfo();
    }

    // Update is called once per frame
    public void UpdatePanelInfo()
    {
        //处理根据排行榜数据 更新面板
        //获取GameDataMgr中的排行榜列表 用于在这里更新
        List<RankInfo> list = GameDataMgr.Instance.rankData.list;
        //根据列表更新面板数据
        for (int i = 0;i < list.Count; i++)
        {
            //名字
            labName[i].content.text = list[i].name;
            //分数
            labScore[i].content.text = list[i].score.ToString();
            //时间 单位为秒
            //把秒数转为时 分 秒
            int time = (int)list[i].time;
            labTime[i].content.text = "";

            //得到几个小时
            if (time / 3600 > 0)
            {
                labTime[i].content.text += time / 3600 + "时";
            }
            if (time % 3600 / 60 > 0 || labTime[i].content.text != null)
            {
                labTime[i].content.text += time % 3600 / 60 + "分";
            }
            labTime[i].content.text += time % 60 + "秒";
        }
    }
}
