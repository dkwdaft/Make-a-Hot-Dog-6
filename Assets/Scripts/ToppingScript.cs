using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToppingScript : MonoBehaviour
{
    public GameObject topping;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item") && other.gameObject.transform.childCount == 2)
        {
            GameObject newTopping = Instantiate(topping);
            newTopping.transform.SetParent(other.gameObject.transform);
            newTopping.transform.localPosition = new Vector3(0, 0, 0);
        }
    }
}
