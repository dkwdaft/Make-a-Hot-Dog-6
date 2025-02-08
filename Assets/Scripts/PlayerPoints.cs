using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerPoints : MonoBehaviour
{
    public int points;
    public TextMeshProUGUI text;

    private void Update()
    {
        text.text = "Points: " + points;
    }
}
