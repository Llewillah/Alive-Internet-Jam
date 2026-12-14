using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public static class LocationFactory
{
    private static List<Location> locations = new List<Location>();
    static LocationFactory() 
    {
        Location home = new Location(0,"Home", Vector2Int.zero);
        locations.Add(home);

        Location street = new Location(1,"Street", new Vector2Int(0, -1));
        locations.Add(street);

        Location shop = new Location(2,"Shop", new Vector2Int(-1, 0));
        locations.Add(shop);
    }

    public static Location GetLocation(Vector2Int pos) 
    {
        return locations.FirstOrDefault(l => l.pos == pos);
    }
}
