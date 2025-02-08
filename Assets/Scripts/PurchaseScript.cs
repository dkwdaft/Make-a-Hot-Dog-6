using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PurchaseScript : MonoBehaviour
{
    public GameObject player, item, destroyed;
    public Vector3 itemPos;
    public int cost;
    public bool destroyItem;

    private void OnMouseDown()
    {
        if (player.GetComponent<PlayerPoints>().points >= cost && Vector3.Distance(player.transform.position, gameObject.transform.position) < 10)
        {
            GameObject newItem = Instantiate(item);
            newItem.transform.position = itemPos;
            player.GetComponent<PlayerPoints>().points -= cost;
            if (destroyItem)
            {
                Destroy(destroyed);
            }
            Destroy(gameObject);
        }
    }
}
