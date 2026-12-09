using System;
using System.Threading;
using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour {

    [SerializeField]
    private TMP_Text timeText;

    private long time;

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
        time += (long) timesekunds;

        timeText.text = formatTime();

        
    }

    public String formatTime() {
        return time/1000f + "";
    }
}
