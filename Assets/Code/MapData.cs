using System;
using UnityEngine;

[Serializable]
public class MapData {

    [SerializeField]
    string mapName;

    [SerializeField]
    string mapSceneName;

    Texture2D image;

    public string getMapName() {
        return mapName;
    }

    public string getMapSceneName() {
        return mapSceneName;
    }

    public Texture2D getImage() {
        return image;
    }

    public void setImage(Texture2D texture) {
        image = texture;
    }

}
