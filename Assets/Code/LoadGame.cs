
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

    [System.Obsolete]
    IEnumerator loadMaps() {

        foreach (MapData data in Maps.GetMaps()) {
            print("generating image for " + data.getMapName());

            var operationLoad = SceneManager.LoadSceneAsync(data.getMapSceneName(), LoadSceneMode.Additive);

            while (!operationLoad.isDone) {
                yield return new WaitForSecondsRealtime(0.5f);
            }

            MapImageCreator mapCreator = FindFirstObjectByType<MapImageCreator>();
            if (mapCreator == null) {
                print("map creator is null");
            }
            data.setImage(mapCreator.renderMap());
            
            var operationUnload = SceneManager.UnloadSceneAsync(data.getMapSceneName());

            while (!operationUnload.isDone) {
                yield return new WaitForSecondsRealtime(0.5f);
            }
        }
        print("done generation images, loading startmeny");

        SceneManager.LoadScene("startMeny", LoadSceneMode.Single);
    }
}
