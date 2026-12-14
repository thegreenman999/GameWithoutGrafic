using System.Collections;
using TMPro;
using UnityEngine;

public class StartGame : MonoBehaviour {

    [SerializeField]
    TMP_Text startingText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Time.timeScale = 0;

        StartCoroutine(startGame());
    }

    // adds a count down before the race starts
    IEnumerator startGame() {
        startingText.text = "5";
        yield return new WaitForSecondsRealtime(1);
        startingText.text = "4";
        yield return new WaitForSecondsRealtime(1);
        startingText.text = "3";
        yield return new WaitForSecondsRealtime(1);
        startingText.text = "2";
        yield return new WaitForSecondsRealtime(1);
        startingText.text = "1";
        yield return new WaitForSecondsRealtime(1);
        startingText.text = "GO!";

        // Starts the race
        Time.timeScale = 1;
        GameManager.startRace();
        yield return new WaitForSecondsRealtime(2);
        startingText.gameObject.SetActive(false);
    }
}
