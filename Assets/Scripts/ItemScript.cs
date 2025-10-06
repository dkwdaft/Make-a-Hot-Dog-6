using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemScript : MonoBehaviour
{
    public GameObject playerCamera;

    private void Update()
    {
        if (gameObject.transform.position.y < -1)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x, 2, gameObject.transform.position.z);

            gameObject.GetComponent<Rigidbody>().linearVelocity = new Vector3(0, 0, 0);
        }
    }

    private void OnMouseDrag()
    {
        gameObject.transform.parent = playerCamera.transform;
        gameObject.transform.localPosition = new Vector3(0,0,1.75f);
    }

    private void OnMouseExit()
    {
        gameObject.transform.parent = null;
    }
}
