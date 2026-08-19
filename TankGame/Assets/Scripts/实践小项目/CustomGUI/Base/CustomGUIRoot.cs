using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteAlways]
public class CustomGUIRoot : MonoBehaviour
{
    //用于存储子对象 所有GUI控件的容器
    private CustomGUIControl[] allControls;

    void Start()
    {
        allControls = this.GetComponentsInChildren<CustomGUIControl>();
    }

    //在这统一绘制子对象控件的内容
    private void OnGUI()
    {
        //通过每一次绘制之前	得到所有子对象控件的	父类脚本
        //编辑状态下 才会一直进行
        //if(!Application.isPlaying)
        //{
            allControls = this.GetComponentsInChildren<CustomGUIControl>();
        //}
        //遍历每一个控件 让其 执行绘制
        for (int i = 0; i < allControls.Length; i++)
        {
            allControls[i].DrawGUI();
        }

    }
}
