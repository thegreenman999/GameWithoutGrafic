
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A static class for saving the map across scenes

public static class Maps {
    private static List<MapData> mapdata = new List<MapData>();

    public static List<MapData> GetMaps() {
        return mapdata;
    }

    public static void addMaps(List<MapData> maps) {
        mapdata.AddRange(maps);
    }

    // Returns the map with the that name
    public static MapData getMapScene(string sceneName) {
        MapData data = null;

        foreach (MapData map in mapdata) {
            if (map.getMapSceneName() == sceneName) {
                data = map;
                break;
            }
        }

        return data;
    }

    // Returns the map with the that scenename
    public static MapData getMap(string name) {
        MapData data = null;

        foreach (MapData map in mapdata) {
            if (map.getMapName() == name) {
                data = map;
                break;
            }
        }

        return data;
    }



}
