using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePanel<T> : MonoBehaviour where T:class//约束
{
    //两个关键的静态成员

    //私有的静态成员变量（申明）
    private static T instance;//继承mono不能去 new一个对象 

    //公共的静态成员属性或者方法（获取）
    public static T Instance => instance;
    //public static T Instance
    //{//和上面的语句一样
    //    get 
    //    { 
    //        return instance; 
    //    }
    //}
    
    private void Awake()
    {
        //在Awake初始化 的原因是
        //在我们的脚本上 在场景上 肯定挂载一次
        //那么我们可以在这个脚本的生命周期函数的Awake中
        //直接记录场景上唯一的这个脚本
        instance = this as T;//相当于初始化
    }
    public virtual void ShowPanel()
    {
        this.gameObject.SetActive(true);
    }

    public virtual void HidePanel()
    {
        this.gameObject.SetActive(false);
    }
}
