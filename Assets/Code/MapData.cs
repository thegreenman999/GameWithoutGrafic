using System;
using UnityEngine;

// Data stored for the maps

[Serializable]
public class MapData {

    [SerializeField]
    string mapName;

    [SerializeField]
    string mapSceneName;

    [SerializeField]
    string mapBestTimeName;

    Texture2D image;

    public string getMapName() {
        return mapName;
    }

    public string getMapSceneName() {
        return mapSceneName;
    }

    public string getMapBestTimeName() {
        return mapBestTimeName;
    }

    public Texture2D getImage() {
        return image;
    }

    public void setImage(Texture2D texture) {
        image = texture;
    }

}
