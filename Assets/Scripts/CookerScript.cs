using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CookerScript : MonoBehaviour
{
    public Material cookedMat;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item"))
        {
            other.gameObject.GetComponent<Renderer>().sharedMaterial = cookedMat;
        }
    }
}
