using UnityEngine;

public class DeliveryScript : MonoBehaviour
{
    public GameObject player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item"))
        {
            gameObject.GetComponent<AudioSource>().Play();
            if (other.gameObject.transform.childCount == 3)
            {
                player.GetComponent<PlayerPoints>().points += 50;
            }
            else if (other.gameObject.transform.childCount == 2)
            {
                player.GetComponent<PlayerPoints>().points += 30;
            }
            else if (other.gameObject.transform.childCount == 1)
            {
                player.GetComponent<PlayerPoints>().points += 10;
            }
            else
            {
                player.GetComponent<PlayerPoints>().points -= 10;
            }

            Destroy(other.gameObject);
        }
    }
}
