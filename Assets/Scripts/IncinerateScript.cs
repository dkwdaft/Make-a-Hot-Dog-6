using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncinerateScript : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item"))
        {
            Destroy(other.gameObject);
            gameObject.GetComponent<AudioSource>().Play();
        }
    }
}
