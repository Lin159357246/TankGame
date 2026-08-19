using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;


/// <summary>
/// PlayerPrefs数据管理类统一管理数据的存储和读取
/// </summary>
public class PlayerPrefsDataManager 
{
    private static PlayerPrefsDataManager instance = new PlayerPrefsDataManager();

    public static PlayerPrefsDataManager Instance
    {
        get
        {
            return instance;
        }
    }

    private PlayerPrefsDataManager()
    {

    }

    /// <summary>
    /// 存储数据
    /// </summary>
    /// <param name="data">数据对象</param>
    /// <param name="keyName">数据对象的唯一Key 自己控制</param>
    public void SaveData(object data ,string keyName) 
    {
        //要通过Type 得到传入数据对象 的所有 字段
        //然后结合 PlayerPrefs来进行存储

        #region 1.获取传入对象的所有字段
        Type dataType = data.GetType();//得到类型

        //得到所有字段
        FieldInfo[] infos = dataType.GetFields();
        for (int i = 0; i < infos.Length; i++)
        {
            Debug.Log(infos[i]);
        }

        #region 2.自己定义一个key规则 进行数据存储
        //我们存储都是通过PlayerPrefs来进行存储的
        //保证key的唯一性	我们就需要自己定一个key的规则

        //我们自己定一个规则
        //keyName_数据类型_字段类型_字段名

        #endregion

        #region 3.遍历这些字段 进行数据存储
        string saveKeyName = "";
        FieldInfo info;
        for (int i = 0; i < infos.Length; i++)
        {
            //对每一个字段进行数据存储
            //得到具体的字段信息
            info = infos[i];
            //通过FieldInfo 可以得到字段的类型 和 名字
            //字段的类型 info.FieldType.Name;
            //字段的名字 info.Name;

            //要根据我们定的key的拼接规则 进行key的生成
            //P1_PlayerInfo_Int32_age
            saveKeyName = keyName +"_" + dataType.Name
                + "_" + info.FieldType.Name + "_" + info.Name;
                ;

            //得到key 按照我们的规则
            //接下来用 PlayerPrefs进行存储
            //如何获取值
            //info.GetValue(data);

            //封装一个方法 专门存储值 
            SaveValue(info.GetValue(data), saveKeyName);


        }
        PlayerPrefs.Save();
    }
    public void SaveValue(object value ,string keyName)
    {
        //用playerprefs存储值 只支持三种类型
        //根据数据类型的不同 来决定使用哪个API进行存储
       
        //判断数据类型是什么类型 然后调用具体的方法存储
        Type fieldType = value.GetType();

        //类型判断
        //判断是不是int
        if (fieldType == typeof(int))
        {
            //Debug.Log("存储int" + keyName);
            #region 加密
            //为int数据加密
            int rValue = (int)value;
            rValue += 10;
            #endregion
            PlayerPrefs.SetInt(keyName, rValue);
        }
        else if (fieldType == typeof(float))
        {
            //Debug.Log("存储float" + keyName);
            PlayerPrefs.SetFloat(keyName, (float)value);
        }
        else if (fieldType == typeof(string))
        {
            //Debug.Log("存储string" + keyName);
            PlayerPrefs.SetString(keyName, value.ToString());
        }
        else if(fieldType == typeof(bool))
        {
            //自己定一个存储bool的规则
            //Debug.Log("存储bool" + keyName);
            PlayerPrefs.SetInt(keyName,(bool)value ?  1 : 0);
        }

        #region 泛型类型数据存储
        //如何判断泛型类的类型
        //通过反射 判断父子关系
        //判断字段是不是IList的子类
        else if (typeof(IList).IsAssignableFrom(fieldType))
        {
            //Debug.Log("存储List" + keyName);
            //父类装子类
            IList Ilist = value as IList;
            //先存储 数量
            PlayerPrefs.SetInt(keyName,(int)Ilist.Count);
            int index = 0;
            foreach (object obj in Ilist)
            {
                //存储具体的值
                //递归
                SaveValue(obj,keyName + index);
                ++index;
            }
        }
        #endregion

        #region 字典类型数据存储
        else if (typeof(IDictionary).IsAssignableFrom(fieldType))
        {
            //Debug.Log("存储Dictionary" + keyName);
            //父类装子类
            IDictionary Idic = value as IDictionary;
            //先存储 数量
            PlayerPrefs.SetInt(keyName, Idic.Count);
            //遍历存储Dic里面的具体值
            //用于区分	表示的	区分	key
            int index = 0;
            foreach (object key in Idic.Keys)
            {
                //存储具体的值
                //递归
                SaveValue(key, keyName + "_key_" + index);
                SaveValue(Idic[key], keyName + "_value_" + index);
                ++index;
            }
        }
        #endregion
        else
        {
            SaveData(value,keyName);
        }
    }
    #endregion



    #endregion


    /// <summary>
    /// 读取数据
    /// </summary>
    /// <param name="type">想要读取数据 的数据类型</param>
    /// <param name="keyName">数据对象唯一的key 自己控制</param>
    /// <returns></returns>
    public object LoadData(Type type,string keyName)
    {
        //不用object 而使用Type 主要目的是节约一行代码 (在外部)
        //假设要读取 Player类型的数据 如果是object 需要在外部new一个对象传入
        ////现在有Type的	你只用传入 一个Type typeof(Player)	然后我在内部动态创建一个对象给你返回出
        //达到了	让你在外部	少写一行代码的作用

        //根据传入的类型和keyName
        //依据你存储数据时key的拼接规则来进行数据的获取赋值返回出去

        //根据传入的Type 创建一个对象 用于存储数据
        object data = Activator.CreateInstance(type);
        //往new出来的对象中 存储数据 
        //得到所有字段
        FieldInfo[] infos = type.GetFields();

        //用于拼接key的字符串
        string loadKeyName = "";
        //用于存储单个字段信息的对象
        FieldInfo info;
        for (int i = 0;i < infos.Length;i++)
        {
            info = infos[i];
            //key的拼接规则 一定是和存储时一模一样 这样才能找到对应数据
            loadKeyName = keyName + "_" + type.Name + "_" +
                info.FieldType.Name + "_" + info.Name;

            //有key就可以结合PlayerPrefs来读取数据
            //填充数据 到data中
            info.SetValue(data,LoadValue(info.FieldType,loadKeyName));
        }
        
        return data;
    }
    /// <summary>
    /// 得到单个数据的方法
    /// </summary>
    /// <param name="fieldtype">字段类型 用于判断用哪个API读取</param>
    /// <param name="keyName">用于获取具体数据的</param>
    /// <returns></returns>
    private object LoadValue(Type fieldType,string keyName)
    {
        //根据字段类型 来判断 用哪个API读取
        if (fieldType == typeof(int))
        {
            #region 解密
            return PlayerPrefs.GetInt(keyName, 0) - 10;
            #endregion

        }
        else if (fieldType == typeof(float))
        {
            return PlayerPrefs.GetFloat(keyName, 0);
        }
        else if (fieldType == typeof(string))
        {
            return PlayerPrefs.GetString(keyName, "");
        }
        else if (fieldType == typeof(bool))
        {
            //根据自定义存储 bool的规则 来进行值的获取
            return PlayerPrefs.GetInt(keyName, 0) == 1 ? true : false;
        }

        #region 读取List成员
        else if (typeof(IList).IsAssignableFrom(fieldType))
        {
            //得到list长度
            int count = PlayerPrefs.GetInt(keyName, 0);
            //实例化一个List对象 来进行赋值
            //用了反射中的Activator 快速实例化List对象 fieldType就是List类型
            IList list = Activator.CreateInstance(fieldType) as IList;
            for (int i = 0; i < count; i++)
            {
                //目的是要得到 List中泛型的类型
                list.Add(LoadValue(fieldType.GetGenericArguments()[0], keyName + i));
            }
            return list;
        }
        #endregion

        #region 读取Dictionary成员
        else if (typeof(IDictionary).IsAssignableFrom(fieldType))
        {
            //得到字典的长度
            int count = PlayerPrefs.GetInt(keyName, 0);
            //实例化一个dictionary对象 来进行赋值
            IDictionary dic = Activator.CreateInstance(fieldType) as IDictionary;
            Type[] keyandvalueType = fieldType.GetGenericArguments();
            for (int i = 0; i < count; i++)
            {
                dic.Add(LoadValue(keyandvalueType[0], keyName + "_key_" + i),
                        LoadValue(keyandvalueType[1], keyName + "_value_" + i)
                    );
            }
            return dic;
        }
        #endregion

        else
        {
            return LoadData(fieldType,keyName);
        }

        return null;
    }
}
