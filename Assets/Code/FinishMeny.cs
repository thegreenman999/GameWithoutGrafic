using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinishMeny : MonoBehaviour {

    [SerializeField]
    Button startMenyButton;

    //[SerializeField]
    //TMP_Text bestTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        // registers the funtion
        startMenyButton.onClick.AddListener(openStartMeny);
    }

    // Loads the start meny scene
    void openStartMeny() {
        SceneManager.LoadScene("StartMeny", LoadSceneMode.Single);
    }
}
