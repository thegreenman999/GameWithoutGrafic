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
    Button nextMapButton;

    [SerializeField]
    Button previosMapButton;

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
        selectMapButton.onClick.AddListener(startRace);
        nextMapButton.onClick.AddListener(loadNextMap);
        previosMapButton.onClick.AddListener(loadPreviosMap);

        if (mapIndex == Maps.GetMaps().Count - 1) {
            nextMapButton.interactable = false;
        }
        if (mapIndex - 1 == -1) {
            previosMapButton.interactable = false;
        }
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

    void loadNextMap() {
        if (mapIndex + 1 == Maps.GetMaps().Count) {
            nextMapButton.interactable = false;
            return;
        }
        mapIndex++;
        loadMap(mapIndex);

        if (mapIndex == Maps.GetMaps().Count -1) {
            nextMapButton.interactable = false;
        }
        print(mapIndex);
        if (mapIndex - 1 == -1) {
            previosMapButton.interactable = false;
        }
        else {
            previosMapButton.interactable = true;
        }
    }

    void loadPreviosMap() {
        if (mapIndex - 1 == -1) {
            nextMapButton.interactable = false;
            return;
        }
        mapIndex--;
        loadMap(mapIndex);

        if (mapIndex == Maps.GetMaps().Count - 1) {
            nextMapButton.interactable = false;
        }
        else {
            nextMapButton.interactable = true;
        }
        if (mapIndex - 1 == -1) {
            previosMapButton.interactable = false;
        }
    }

    void back() {
        gameObject.SetActive(false);
        startMeny.SetActive(true);
    }

    void startRace() {
        SceneManager.LoadScene(Maps.GetMaps()[mapIndex].getMapSceneName(), LoadSceneMode.Single);
        SceneManager.LoadScene("GameUI", LoadSceneMode.Additive);
    }
}
