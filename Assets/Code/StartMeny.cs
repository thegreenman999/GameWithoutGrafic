using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMeny : MonoBehaviour {
    [SerializeField]
    Button startButton;

    [SerializeField]
    Button settingsButton;

    [SerializeField]
    GameObject settingsMeny;

    [SerializeField]
    GameObject selectMapMeny;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        // Registers the buttons funktion
        startButton.onClick.AddListener(start);
        settingsButton.onClick.AddListener(setttings);
    }

    // Opens the select map meny
    void start() {
        gameObject.SetActive(false);
        selectMapMeny.SetActive(true);
    }

    // Opens the settings meny
    void setttings() {
        gameObject.SetActive(false);
        settingsMeny.SetActive(true);
    }
    
}
