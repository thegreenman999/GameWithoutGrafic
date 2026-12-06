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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        startButton.onClick.AddListener(start);
        settingsButton.onClick.AddListener(setttings);
    }


    void start() {
        SceneManager.LoadScene("GravalRoad", LoadSceneMode.Single);
        SceneManager.LoadScene("GameUI", LoadSceneMode.Additive);
    }

    void setttings() {
        gameObject.SetActive(false);
        settingsMeny.SetActive(true);
    }
    
}
