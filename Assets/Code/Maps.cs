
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
        foreach (MapData map in mapdata) {
            if (map.getMapSceneName() == sceneName) {
                return map;
            }
        }

        return null;
    }

    // Returns the map with the that scenename
    public static MapData getMap(string name) {
        foreach (MapData map in mapdata) {
            if (map.getMapName() == name) {
                return map;
            }
        }

        return null;
    }



}
