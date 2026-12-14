using System.Collections.Generic;
using UnityEngine;

// A static class for holding the keybinds in the game
public static class KeyBindManager {

    // A list of the keybind that is in the game
    private static List<KeyBind> keybinds = new List<KeyBind>() {
        new KeyBind(KeyCode.W, "accelerat"),
        new KeyBind(KeyCode.S, "break"),
        new KeyBind(KeyCode.A, "left"),
        new KeyBind(KeyCode.D, "right"),
        new KeyBind(KeyCode.Space, "handbreak"),
        new KeyBind(KeyCode.Escape, "pause")
    };

    // Returns the list of KeyBinds
    public static List<KeyBind> GetKeyBinds() {
        return keybinds;
    }

    // Returns the keyCode asignd to the key name
    public static KeyCode getKeyCode(string key) {
        KeyCode keyCode = KeyCode.None;
        foreach (KeyBind keyBind in keybinds) {
            if (keyBind.getName().Equals(key)) {
                keyCode = keyBind.getBind();
                break;
            }
        }

        return keyCode;
    }

    // Returns the KeyBind class that is for the key
    public static KeyBind GetKeyBind(string key) {
        KeyBind keyBind1 = null;
        foreach (KeyBind keyBind in keybinds) {
            if (keyBind.getName().Equals(key)) {
                keyBind1 = keyBind;
                break;
            }
        }

        return keyBind1;
    }

    // Sets the keycode of the keybind with the name
    public static void setKeyBind(string key, KeyCode keyCode) {
        foreach (KeyBind keyBind in keybinds) {
            if (keyBind.getName().Equals(key)) {
                keyBind.setBind(keyCode);
                PlayerPrefs.SetInt(keyBind.getName(), (int) keyBind.getBind());
                break;
            }
        }
    }

}
