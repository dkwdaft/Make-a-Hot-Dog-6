using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GreenBeanDetector : MonoBehaviour
{
    public GameObject door;

    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("GreenBean"))
        {
            Destroy(door);
            Destroy(col.gameObject);
        }
    }
}
