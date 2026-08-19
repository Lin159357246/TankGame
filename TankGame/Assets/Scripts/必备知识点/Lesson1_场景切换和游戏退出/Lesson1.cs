using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Lesson1 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        #region 1.场景切换
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //切换到场景2
            //直接写代码切换场景 可能会报错 原因是没有把该场景加载到场景列表当中
            //场景列表中 默认运行 0 的场景
            SceneManager.LoadScene("Test2");

            //Application.LoadLevel("Test2");//老方法过时 用不会报错 只是有警告 可以使用
        }
        #endregion

        #region 2.退出游戏
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            //执行这句代码 就会退出游戏 但是在编辑模式下 没有作用
            //一定是发布游戏后 使用
            Application.Quit();
        }
        #endregion

    }
}
