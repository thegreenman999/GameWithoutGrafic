
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadGame : MonoBehaviour {
    [SerializeField]
    List<MapData> maps = new List<MapData>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [System.Obsolete]
    void Start() {

        Maps.addMaps(maps);

        StartCoroutine(loadMaps());
        
    }

    IEnumerator loadMaps() {
        // Iterats over the maps
        foreach (MapData data in Maps.GetMaps()) {
            print("generating image for " + data.getMapName());
            // Loads the map
            var operationLoad = SceneManager.LoadSceneAsync(data.getMapSceneName(), LoadSceneMode.Additive);
            // Waits until the map is loaded
            while (!operationLoad.isDone) {
                yield return new WaitForSecondsRealtime(0.5f);
            }

            // Gets the map image generator and sets the maps image to map image
            MapImageCreator mapCreator = FindFirstObjectByType<MapImageCreator>();
            if (mapCreator == null) {
                print("map creator is null");
            }
            data.setImage(mapCreator.renderMap());
            
            // Unloads the map
            var operationUnload = SceneManager.UnloadSceneAsync(data.getMapSceneName());

            // Waits until the map is unloaded
            while (!operationUnload.isDone) {
                yield return new WaitForSecondsRealtime(0.5f);
            }
        }
        print("done generation images, loading startmeny");

        // Loads the start meny
        SceneManager.LoadScene("startMeny", LoadSceneMode.Single);
    }
}
