using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpeedcookCheck : MonoBehaviour
{
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Item"))
        {
            if (col.gameObject.transform.childCount == 2 && col.gameObject.transform.localScale != new Vector3(1, 1, 1))
            {
                SceneManager.LoadScene("Minigame Selector");
            }
            else
            {
                gameObject.GetComponent<AudioSource>().Play();
            }
        }
    }
}
