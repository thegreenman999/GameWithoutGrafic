using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinishMeny : MonoBehaviour {

    [SerializeField]
    Button startMenyButton;

    [SerializeField]
    TMP_Text lastTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        // registers the funtion
        startMenyButton.onClick.AddListener(openStartMeny);

        MapData data = Maps.getMapScene(PlayerPrefs.GetString("currentMap"));
        string bestTimeName = data.getMapBestTimeName();
        

        // Sets the last time text
        lastTime.text = "Your time was " + TimeManager.formatTime(PlayerPrefs.GetInt("lastTime"))
            + "\nYour best time is " + (PlayerPrefs.HasKey(bestTimeName) ? TimeManager.formatTime(PlayerPrefs.GetInt(bestTimeName)) : "--");
    }

    // Loads the start meny scene
    void openStartMeny() {
        SceneManager.LoadScene("StartMeny", LoadSceneMode.Single);
    }
}
