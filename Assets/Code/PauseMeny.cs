using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMeny : MonoBehaviour {

    [SerializeField]
    Button ResumeButton;

    [SerializeField]
    Button RespawnButton;

    [SerializeField]
    Button ResetButton;

    [SerializeField]
    Button ExitButton;

    [SerializeField]
    GameObject pauseMeny;

    bool active = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        ResumeButton.onClick.AddListener(resume);
        RespawnButton.onClick.AddListener(respawn);
        ResetButton.onClick.AddListener(reset);
        ExitButton.onClick.AddListener(exit);
    }

    // Update is called once per frame
    void Update() {
        // Checks if the pause keybind is true and the meny is not active
        if (Input.GetKeyDown(KeyBindManager.getKeyCode("pause")) && !active && GameManager.hasRaceStarted()) {
            pauseMeny.SetActive(true);
            Time.timeScale = 0;
            active = true;
        }
        // Checks if the pause keybind is true and the meny is active
        else if (Input.GetKeyDown(KeyBindManager.getKeyCode("pause")) && active) {
            resume();
        }
    }

    // Sets timescale to 1 and deactivates the meny
    void resume() {
        pauseMeny.SetActive(false);
        Time.timeScale = 1;
        active = false;
    }

    void respawn() {
        CheckPointManager manager = FindFirstObjectByType<CheckPointManager>();

        manager.setCarRespawned(manager.gameObject);
        resume();
    }

    // Resets the map by reloading the scenes for the race
    void reset() {
        MapData data = Maps.getMapScene(PlayerPrefs.GetString("currentMap"));

        SceneManager.LoadScene(data.getMapSceneName());
        foreach (string scene in data.getExtraScenes())
        {
            SceneManager.LoadScene(scene, LoadSceneMode.Additive);
        }
    }

    // Exits the Race by loading the startmeny
    void exit() {
        SceneManager.LoadScene("StartMeny", LoadSceneMode.Single);
    }

}
