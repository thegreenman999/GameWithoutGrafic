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
        // Registers the button funktions
        backButton.onClick.AddListener(back);
        selectMapButton.onClick.AddListener(startRace);
        nextMapButton.onClick.AddListener(loadNextMap);
        previosMapButton.onClick.AddListener(loadPreviosMap);

        // check the buttons for more maps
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
        // loads the first map
        loadMap(mapIndex);
    }

    private void loadMap(int index) {
        // Gets the map data
        MapData mapData = Maps.GetMaps()[index];

        // Sets the map selection map to the image maps
        image.texture = mapData.getImage();

        string highscoreTime;
        // Checks if the map has a best time
        if (PlayerPrefs.HasKey(mapData.getMapBestTimeName())) {
            // Gets the best time
            highscoreTime = TimeManager.formatTime(PlayerPrefs.GetInt(mapData.getMapBestTimeName()));
        }
        else {
            // else sets the text to --
            highscoreTime = "--";
        }
        highscoreText.text = highscoreTime;
    }

    void loadNextMap() {
        // Check if the current maps is the last one
        if (mapIndex + 1 == Maps.GetMaps().Count) {
            nextMapButton.interactable = false;
            return;
        }

        // Loads the next map data
        mapIndex++;
        loadMap(mapIndex);

        // Checks if the is more maps
        if (mapIndex == Maps.GetMaps().Count -1) {
            nextMapButton.interactable = false;
        }
        
        // Checks if the are any previos maps
        if (mapIndex - 1 == -1) {
            previosMapButton.interactable = false;
        }
        else {
            previosMapButton.interactable = true;
        }
    }

    void loadPreviosMap() {
        // Checks if the map is the first map
        if (mapIndex - 1 == -1) {
            previosMapButton.interactable = false;
            return;
        }

        // Load the previos map data
        mapIndex--;
        loadMap(mapIndex);

        // Checks if there are any more maps
        if (mapIndex == Maps.GetMaps().Count - 1) {
            nextMapButton.interactable = false;
        }
        else {
            nextMapButton.interactable = true;
        }
        // Checks if there is any more previos maps
        if (mapIndex - 1 == -1) {
            previosMapButton.interactable = false;
        }
    }

    // returns to the start
    void back() {
        gameObject.SetActive(false);
        startMeny.SetActive(true);
    }

    // starts the selected map
    void startRace() {
        MapData data = Maps.GetMaps()[mapIndex];

        SceneManager.LoadScene(data.getMapSceneName(), LoadSceneMode.Single);
        PlayerPrefs.SetString("currentMap", data.getMapSceneName());
        foreach (string scene in data.getExtraScenes()) {
            SceneManager.LoadScene(scene, LoadSceneMode.Additive);
        }
    }
}
