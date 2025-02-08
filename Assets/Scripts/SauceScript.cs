using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SauceScript : MonoBehaviour
{
    public GameObject sauce;
    public Material sauceMat;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item") && other.gameObject.transform.childCount == 1)
        {
            GameObject newSauce = Instantiate(sauce);
            newSauce.transform.SetParent(other.gameObject.transform);
            newSauce.GetComponent<Renderer>().sharedMaterial = sauceMat;
            newSauce.transform.localPosition = new Vector3(0, 0.5f, 0);
            newSauce.transform.localScale = new Vector3(0.5f, 0.45f, 0.25f);
            newSauce.transform.localRotation = new Quaternion(90, 0, 0, 90);
        }
    }
}