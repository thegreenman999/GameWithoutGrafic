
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


    
}
