using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BunScript : MonoBehaviour
{
    public GameObject bun;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item") && other.gameObject.transform.childCount == 0)
        {
            GameObject newBun = Instantiate(bun);

            newBun.transform.SetParent(other.gameObject.transform);
            newBun.transform.localPosition = new Vector3(0, -0.25f, 0);
            newBun.transform.localScale = new Vector3(1.5f, 0.75f, 0.75f);
            newBun.transform.localRotation = new Quaternion(0, 0, 0, 0);
        }
    }
}
