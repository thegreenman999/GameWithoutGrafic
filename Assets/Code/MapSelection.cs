using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapSelection : MonoBehaviour {

    [SerializeField]
    Button backButton;
    [SerializeField]
    Button selectMapButton;

    [SerializeField]
    GameObject startMeny;

    [SerializeField]
    TMP_Text highscoreText;

    [SerializeField]
    RawImage image;

    private int mapIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        backButton.onClick.AddListener(back);
        selectMapButton.onClick.AddListener(start);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable() {
        loadMap(mapIndex);
    }

    private void loadMap(int index) {
        MapData mapData = Maps.GetMaps()[index];

        image.texture = mapData.getImage();

        string highscoreTime;
        if (PlayerPrefs.HasKey("Highscore")) {
            highscoreTime = TimeManager.formatTime(PlayerPrefs.GetInt("Highscore"));
        }
        else {
            highscoreTime = "--";
        }
        highscoreText.text = highscoreTime;
    }

    void back() {
        gameObject.SetActive(false);
        startMeny.SetActive(true);
    }

    void start() {
        SceneManager.LoadScene("GravalRoad", LoadSceneMode.Single);
        SceneManager.LoadScene("GameUI", LoadSceneMode.Additive);
    }
}
