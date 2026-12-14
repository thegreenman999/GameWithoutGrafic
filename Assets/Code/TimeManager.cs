using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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

        timeText.text = formatTime(time);

        
    }

    public static String formatTime(int time) {
        return time/1000f + "";
    }

    public void saveTime() {
        PlayerPrefs.SetInt("lastTime", time);
        MapData data = Maps.getMapScene(PlayerPrefs.GetString("currentMap"));
        string bestTimeName = data.getMapBestTimeName();

        if (PlayerPrefs.HasKey(bestTimeName)) {
            if (PlayerPrefs.GetInt(bestTimeName) > time) {
                PlayerPrefs.SetInt(bestTimeName, time);
                return;
            }         
        }
        else {
            PlayerPrefs.SetInt(bestTimeName, time);
        }
    }
}
