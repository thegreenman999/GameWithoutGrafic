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
        if (Input.GetKey(KeyBindManager.getKeyCode("pause")) && !active) {
            gameObject.SetActive(true);
            Time.timeScale = 0;
            active = true;
        }
        else if (Input.GetKey(KeyBindManager.getKeyCode("pause")) && active) {
            gameObject.SetActive(false);
            Time.timeScale = 1;
            active = false;
        }
    }

    void resume() {
        gameObject.SetActive(false);
        Time.timeScale = 1;
        active = false;
    }

    void respawn() {
        
    }
    void reset() {
        
    }
    void exit() {
        SceneManager.LoadScene("StartMeny", LoadSceneMode.Single);
    }

}
