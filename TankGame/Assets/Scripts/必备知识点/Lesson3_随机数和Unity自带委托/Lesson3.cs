using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Lesson3 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        #region 1.随机数
        //C#中的随机数
        //Random r = new Random();会报错
        System.Random r = new System.Random();//这样才行
        r.Next(1,99);


        //Unity中的随机数
        //Unity中的Random  非   C#中的Random
        int randomNum = Random.Range(0, 100);//0 ~ 99 int 左包含 右不包含
        print(randomNum);

        float randomNumF = Random.Range(1.1f, 99.9f);//1.1f ~ 99.9f float 左右都包含


        #endregion

        #region 2.委托相关
        //C# 的委托
        System.Action ac = () =>
        {
            print("123");
        };

        System.Action<int, float> ac2 = (i,f) =>
        {

        };  

        System.Func<int> func1 = () =>
        {
        return 1; 
        };
        System.Func<int,string> func2 = (i) =>
        {
            return "123";//返回值为后面的string类型
        };


        //Unity的委托
        UnityAction uac = () =>
        {
            
        };

        UnityAction<string> uac2 = (i) =>
        {

        };
        #endregion
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
