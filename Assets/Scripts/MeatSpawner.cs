using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeatSpawner : MonoBehaviour
{
    public Transform player;
    public Material[] material;
    public Material meatMat;
    public Renderer rend;
    public GameObject meat, playerCamera;
    public Vector3 spawnPosition;

    private void Start()
    {
        rend.enabled = true;
    }

    private void OnMouseDown()
    {
        if (Vector3.Distance(gameObject.transform.position, player.transform.position) < 10)
        {
            GameObject importedMeat = Instantiate(meat);
            importedMeat.transform.position = spawnPosition;
            importedMeat.GetComponent<ItemScript>().playerCamera = playerCamera;
            importedMeat.GetComponent<Renderer>().sharedMaterial = meatMat;
        }
    }

    private void Update()
    {
        if (Vector3.Distance(gameObject.transform.position, player.transform.position) < 10)
        {
            rend.sharedMaterial = material[0];
        }
        else
        {
            rend.sharedMaterial = material[1];
        }
    }
}
