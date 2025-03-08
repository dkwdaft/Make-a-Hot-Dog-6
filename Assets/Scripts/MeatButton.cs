using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeatButton : MonoBehaviour
{
    public GameObject display, meatSpawner;

    private void OnMouseDown()
    {
        display.GetComponent<Renderer>().sharedMaterial = gameObject.GetComponent<Renderer>().sharedMaterial;
        meatSpawner.GetComponent<MeatSpawner>().meatMat = gameObject.GetComponent<Renderer>().sharedMaterial;
    }
}
