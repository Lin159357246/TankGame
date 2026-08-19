using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float time = 2;
    // Start is called before the first frame update
    void Start()
    {
        //延迟移除
        Destroy(this.gameObject,time);
    }
}
