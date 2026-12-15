using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Location
{
    public int id { get; }
    public string name { get; }
    public Vector2Int pos { get; }

    public Location(int id, string name, Vector2Int pos)
    {
        this.id = id;
        this.name = name;
        this.pos = pos;
    }
}
