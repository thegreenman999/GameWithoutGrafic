using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class KeyBindButton : MonoBehaviour {

    [SerializeField]
    Button resetButton;

    [SerializeField]
    Button hotKeyButton;

    [SerializeField]
    TMP_Text keybindText;

    KeyBind keyBind;

    bool rebinding = false;

    // initalation funktion for the KeyBind button
    public void init(KeyBind key) {
        keyBind = key;
        keybindText.text = keyBind.getName();
        updatetext();
        // Registers the button funtion
        resetButton.onClick.AddListener(reset);
        hotKeyButton.onClick.AddListener(rebind);

    }

    private void Update() {
        if (!rebinding) {
            return;
        }

        // checks all keys if any is press and sets the keybind to that keycode
        foreach (KeyCode vKey in System.Enum.GetValues(typeof(KeyCode))) {
            if (Input.GetKey(vKey)) {
                
                keyBind.setBind(vKey);
                updatetext();
                rebinding = false;
            }
        }

    }

    // The funtion for toggeling the rebinding action
    void rebind() {
        rebinding = true;

        hotKeyButton.GetComponentInChildren<TMP_Text>().text = "Rebinding";
    }

    // Reset funtion for the key
    void reset() {
        keyBind.reset();
        updatetext();
    }

    // Updates the text to the keybind name
    void updatetext() {
        hotKeyButton.GetComponentInChildren<TMP_Text>().text = keyBind.getBind().ToString();
    }

}
