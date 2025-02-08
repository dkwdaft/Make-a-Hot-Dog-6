using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestItemScript : MonoBehaviour
{
    public GameObject questGiver, player;
    public int reward;

    private void OnMouseDown()
    {
        if (questGiver.GetComponent<NPCScript>().questStart)
        {
            CompleteQuest();
        }
    }

    void CompleteQuest()
    {
        questGiver.GetComponent<AudioSource>().Play();
        player.GetComponent<PlayerPoints>().points += reward;
        Destroy(gameObject);
    }
}
