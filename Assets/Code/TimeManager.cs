using System;
using System.Threading;
using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour {

    [SerializeField]
    private TMP_Text timeText;

    private int time;

    private void Awake() {

    }

    private void OnDisable() {
        
    }

    // Update is called once per frame
    void Update() {
        if (!GameManager.hasRaceStarted()) {
            return;
        }

        if (GameManager.hasRaceEnded()) {
            return;
        }

        
        float timesekunds = Time.deltaTime * 1000;
        time += (int) timesekunds;

        timeText.text = formatTime();

        
    }

    public String formatTime() {
        return time/1000f + "";
    }

    public void saveTime() {
        if (PlayerPrefs.HasKey("Highscore")) {
            if (PlayerPrefs.GetInt("Highscore") < time) {
                PlayerPrefs.SetInt("Highscore", time);
                return;
            }         
        }
        PlayerPrefs.SetInt("Highscore", time);
    }
}
