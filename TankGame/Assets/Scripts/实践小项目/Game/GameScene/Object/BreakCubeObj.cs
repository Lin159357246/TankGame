using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakCubeObj : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Destroy(this.gameObject);
    }
}
