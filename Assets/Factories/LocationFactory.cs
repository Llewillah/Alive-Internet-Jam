using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public static class LocationFactory
{
    private static List<Location> _locations { get; } = new List<Location>();
    static LocationFactory() 
    {
        Location home = new Location(0,"Home", Vector2Int.zero, 0);
        _locations.Add(home);

        Location street = new Location(1,"Street", new Vector2Int(0, -1), -15, true);
        _locations.Add(street);

        Location shop = new Location(2,"Shop", new Vector2Int(-1, 0), 0);
        _locations.Add(shop);
    }

    public static Location GetLocation(Vector2Int pos) 
    {
        return _locations.FirstOrDefault(l => l.mapPos == pos);
    }
}
