using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson2 : MonoBehaviour
{
    public Texture2D tex;
    // Start is called before the first frame update
    void Start()
    {
        #region 1.隐藏鼠标
        //Cursor.visible = false;//隐藏
        Cursor.visible = true;//显示
        #endregion

        #region 2.锁定鼠标
        //None 不锁定
        //Locked 锁定 鼠标被限制在屏幕 中心点 鼠标默认隐藏
        //Confined 限制在窗口范围内
        //Cursor.lockState = CursorLockMode.Locked;
        #endregion

        #region 3.设置鼠标图片
        //1.参数一:光标图片
        //2.参数二:偏移位置 相对图片左上角
        //3.参数三：平台支持的光标模式(硬件或软件)
        Cursor.SetCursor(tex,Vector2.zero,CursorMode.Auto);
        #endregion
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
