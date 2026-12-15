using System;
using System.Collections.Generic;
using Unity.VisualScripting;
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

    [SerializeField]
    List<string> extraScenes;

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

    public List<string> getExtraScenes() {
        return extraScenes;
    }

    public Texture2D getImage() {
        return image;
    }

    public void setImage(Texture2D texture) {
        image = texture;
    }

}
