using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HOTDOGManager : MonoBehaviour
{
    public AudioSource introLine, bLine1, hurtLine;
    public int health;

    private void Start()
    {
        health = 3;
    }

    private void Update()
    {
        if (health <= 0)
        {
            SceneManager.LoadScene("WinScreen");
        }
    }

    private void OnCollisionEnter(Collision col)
    {
        print("touched");
        if (col.gameObject.CompareTag("CompleteHotdog"))
        {
            Destroy(col.gameObject);
            Damage();
        }
    }

    void Damage()
    {
        health -= 1;
        hurtLine.Play();
    }
}
