using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMeny : MonoBehaviour {

    [SerializeField]
    Transform scrollviewObject;
    [SerializeField]
    GameObject keybindButtonPrefab;

    [SerializeField]
    Button backButton;

    [SerializeField]
    GameObject startMeny; 



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start() {
        // Registers the button funktion
        backButton.onClick.AddListener(back);


        int index = 0;

        // Iteratis over the keybinds and adds a key bind button to the settings meny
        foreach (KeyBind keyBind in KeyBindManager.GetKeyBinds()) {
            // Creates the keybind button and gets the Keybindbutton class
            KeyBindButton keyBindButton = Instantiate(keybindButtonPrefab, new Vector3(0,-125*index,0), Quaternion.identity).GetComponent<KeyBindButton>();
            // Sets the parent to the scroll view
            keyBindButton.gameObject.transform.SetParent(scrollviewObject, false);

            // Initsilas the button with a keybind
            keyBindButton.init(keyBind);

            index++;
        }
    } 

    // Close the settings meny
    void back() {
        gameObject.SetActive(false);
        startMeny.SetActive(true);
    }

}
