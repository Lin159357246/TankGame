using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerObj : TankBaseObj
{
    //当前装备的武器
    public WeaponObj nowWeapon;

    //武器父对象位置
    public Transform weaponPos;

    // Update is called once per frame
    void Update()
    {
        //1.前进后退 ws控制前进后退
        //知识点1.transform位移
        //知识点2.input轴向输入检测

        this.transform.Translate(Input.GetAxis("Vertical") * Vector3.forward * moveSpeed * Time.deltaTime);

        //2.旋转 ad控制旋转
        //知识点1.transfrom旋转
        //知识点2.input轴向输入检测
        this.transform.Rotate(Input.GetAxis("Horizontal") * Vector3.up * roundSpeed * Time.deltaTime);

        //3.控制炮塔旋转 鼠标旋转
        //知识点1.transfrom旋转
        //知识点2.input鼠标轴向输入检测
        tankHead.transform.Rotate(Input.GetAxis("Mouse X") * Vector3.up * headRoundSpeed * Time.deltaTime);

        //4.开火
        //知识点input
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }

    }

    //重写父类中的行为 玩家可能存在 特殊处理
    public override void Fire()
    {
        if(nowWeapon != null)
        {
            nowWeapon.Fire();
        }
    }

    public override void Dead()
    {
        //这里不执行父类的死亡 因为玩家坦克摄像机是他的子对象
        //如果 执行父类死亡 会把坦克从场景移除 那么摄像机也消失
        //base.Dead();
        //处理失败逻辑 显示失败面板即可
        Time.timeScale = 0;
        LosePanel.Instance.ShowPanel();
    }

    //受伤
    public override void Wound(TankBaseObj otherTank)
    {
        base.Wound(otherTank);
        //更新主面板血条
        GamePanel.Instance.UpdateHp(this.maxHp, this.Hp);
    }

    /// <summary>
    /// 切换武器
    /// </summary>
    /// <param name="obj"></param>
    public void ChangeWeapon(GameObject weapon)
    {
        if (nowWeapon != null)
        {
            //删除当前拥有的武器
            Destroy(nowWeapon.gameObject);
            nowWeapon = null;
        }
        //切换武器
        //创建出 武器 设置他的父对象 并且保证缩放没问题
        GameObject weaponObj = Instantiate(weapon,weaponPos,false);
        nowWeapon = weaponObj.GetComponent<WeaponObj>();
        nowWeapon.SetFather(this);
    }
}
