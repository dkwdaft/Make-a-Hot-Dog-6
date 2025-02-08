using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinScript : MonoBehaviour
{
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            col.gameObject.transform.SetParent(null);
            col.gameObject.transform.position = new Vector3(-30, 1, 0);
            col.gameObject.GetComponent<PlayerPoints>().points += 100;
        }
    }
}
