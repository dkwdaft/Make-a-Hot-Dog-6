using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalScript : MonoBehaviour
{
    public Vector3 teleportPosition;
    public GameObject station;
    public bool nullxiety;

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.CompareTag("Item") | col.gameObject.CompareTag("Player"))
        {
            if (nullxiety)
            {
                col.gameObject.transform.SetParent(null);
            }
            else
            {
                col.gameObject.transform.SetParent(station.transform);
            }
            col.gameObject.transform.localPosition = teleportPosition;
        }
    }
}