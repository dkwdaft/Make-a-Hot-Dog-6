using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCScript : MonoBehaviour
{
    public GameObject text, exclamationMark;
    public bool talking, questStart, hasQuest;

    private void Start()
    {
        text.SetActive(false);
        talking = false;
        questStart = false;
    }

    private void OnMouseDown()
    {
        if (!talking)
        {
            text.SetActive(true);
            talking = true;
            questStart = true;
            if (hasQuest)
            {
                exclamationMark.SetActive(false);
            }
        }
    }
}
