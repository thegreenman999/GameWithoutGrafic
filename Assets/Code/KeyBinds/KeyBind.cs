using Unity.VisualScripting;
using UnityEngine;

public class KeyBind {
    private KeyCode defaltKey;

    private KeyCode keybind;

    private string keyName = "";

    public KeyBind(KeyCode defaltKeyCode, string keyName) {
        this.defaltKey = defaltKeyCode;
        if (PlayerPrefs.HasKey(keyName)) { 
            KeyCode keyCode = (KeyCode) PlayerPrefs.GetInt(keyName);
            keybind = keyCode;
        }
        else {
            keybind = defaltKeyCode;
        }
        this.keyName = keyName;
    }

    public void setBind(KeyCode key) {
        PlayerPrefs.SetInt(keyName, (int)key);
        PlayerPrefs.Save();
        keybind = key;
    }

    public KeyCode getBind() {
        return keybind;
    }

    public string getName() {
        return keyName;
    }

    public void reset() {
        keybind = defaltKey;
    }

}