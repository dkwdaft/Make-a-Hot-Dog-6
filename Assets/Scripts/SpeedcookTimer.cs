using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SpeedcookTimer : MonoBehaviour
{
    public int timeStart, timerInt;
    public float timer;
    public TextMeshProUGUI text;

    // Start is called before the first frame update
    void Start()
    {
        timer = timeStart;
    }

    // Update is called once per frame
    void Update()
    {
        timerInt = (int)timer;

        text.text = "Time: " + timerInt;

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            SceneManager.LoadScene("Minigame Selector");
        }
    }
}
