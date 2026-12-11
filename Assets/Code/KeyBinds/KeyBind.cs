using Unity.VisualScripting;
using UnityEngine;

public class KeyBind {
    private KeyCode defaltKey;

    private KeyCode keybind;

    private string keyName = "";

    // the constructor for the class
    public KeyBind(KeyCode defaltKeyCode, string keyName) {
        this.defaltKey = defaltKeyCode;
        // Checks if the player prefrens has the key scored and sets the bind else the defalt 
        if (PlayerPrefs.HasKey(keyName)) { 
            KeyCode keyCode = (KeyCode) PlayerPrefs.GetInt(keyName);
            keybind = keyCode;
        }
        else {
            keybind = defaltKeyCode;
        }
        this.keyName = keyName;
    }

    // Sets the KeyCode of the key
    public void setBind(KeyCode key) {
        PlayerPrefs.SetInt(keyName, (int)key);
        PlayerPrefs.Save();
        keybind = key;
    }

    // Returns the KeyCode of the beys
    public KeyCode getBind() {
        return keybind;
    }

    // Returns the name of the key
    public string getName() {
        return keyName;
    }

    // Resets the key to defalt key
    public void reset() {
        keybind = defaltKey;
    }

}