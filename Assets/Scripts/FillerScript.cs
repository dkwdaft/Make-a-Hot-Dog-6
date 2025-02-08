using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FillerScript : MonoBehaviour
{
    public Vector3 direction;
    public int speed;

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.Rotate(direction * speed * Time.deltaTime);
    }
}
