using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterObj : TankBaseObj
{


    //1.要让坦克在两个点之间来回的移动
    //当前的目标点
    private Transform targetPos;

    //随机用的点 外面去关联
    public Transform[] randomPos;

    private void Start()
    {
        RandomPos();
    }
    //2.坦克要一直盯着自己的目标
    public Transform lookAtTarget;

    //3.当目标到达一定范围内过后 间隔一段时间  攻击一下目标
    //开火距离 当小于这个距离时 就会主动攻击
    public float fireDis = 5;
    //为了避免太难 加个攻击间隔时间
    public float fireOffsetTime = 1;
    private float nowTime = 0;

    //开火点
    public Transform[] shootPos;

    //子弹预设体
    public GameObject bulletObj;

    //两张血条的图 外面关联
    public Texture maxHpBk;
    public Texture hpBk;

    //之所以没有new 是因为结构体 不需要new
    private Rect maxHpRect;//= new Rect();
    private Rect hpRect; //= new Rect();

    //显示血条计时用时间
    private float showTime;
    void Update()
    {
        #region 多个点之间的随机移动
        //看向自己的目标点
        this.transform.LookAt(targetPos);
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

        //知识点Vector3有一个得到两个点的距离的方法
        //距离过小时 认为到达目的地 重新随机一个点
        if (Vector3.Distance(this.transform.position, targetPos.position) < 0.05f)
        {
            RandomPos();
        }
        #endregion

        #region 看向自己的目标
        if (lookAtTarget != null)
        {
            tankHead.LookAt(lookAtTarget);

            //当自己和玩家的距离小于等于 配置的 开火距离时
            if (Vector3.Distance(this.transform.position, lookAtTarget.position) <= fireDis)
            {
                nowTime += Time.deltaTime;
                if (nowTime >= fireOffsetTime)
                {
                    Fire();
                    nowTime = 0;
                }
            }
        }
        #endregion

    }

    private void RandomPos()
    {
        if(randomPos.Length == 0)
        {
            return;

        }
        targetPos = randomPos[Random.Range(0, randomPos.Length)];


    }

    public override void Fire()
    {
        for (int i = 0; i < shootPos.Length; i++)
        {
            GameObject obj = Instantiate(bulletObj, shootPos[i].position, shootPos[i].rotation);
            //设置子弹的拥有者 用于进行伤害计算
            BulletObj bullet = obj.GetComponent<BulletObj>(); 
            bullet.SetFather(this);
        }
    }

    public override void Dead()
    {
        base.Dead();
        //当移动怪物 死亡时
        GamePanel.Instance.AddScore(10);
    }

    //血条UI绘制
    private void OnGUI()
    {
        if (showTime > 0)
        {
            showTime -= Time.deltaTime;
            //画图 画血条
            //1.把怪物当前位置 转为 屏幕位置
            //摄像机里面提供了API可以将世界坐标转为屏幕坐标
            Vector3 screenPos = Camera.main.WorldToScreenPoint(this.transform.position);

            //2.屏幕位置 转为GUI位置
            //知识点 如何得到当前屏幕 的分辨率高 Screen.height
            screenPos.y = Screen.height - screenPos.y;

            //然后绘制
            //知识点GUI图片绘制
            //画底图
            maxHpRect.x = screenPos.x - 50;
            maxHpRect.y = screenPos.y - 50;

            maxHpRect.width = 100;
            maxHpRect.height = 15;
            GUI.DrawTexture(maxHpRect, maxHpBk);

            //画血图
            hpRect.x = screenPos.x - 50;
            hpRect.y = screenPos.y - 50;

            //根据血量和最大血量的百分比 决定画多宽
            hpRect.width = (float)Hp / maxHp * 100f;
            hpRect.height = 15;
            GUI.DrawTexture(hpRect, hpBk);
        }
        
    }
    public override void Wound(TankBaseObj otherTank)
    {
        base.Wound(otherTank);
        //设置显示血条的时间
        showTime = 3;

    }
}
