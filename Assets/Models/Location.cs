using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Location
{
    public int id { get; }
    public string name { get; }
    public Vector2Int mapPos { get; }
    public int yPos { get; }
    public bool moveableCam { get; }

    public Location(int id, string name, Vector2Int mapPos, int yPos, bool moveableCam = false)
    {
        this.id = id;
        this.name = name;
        this.mapPos = mapPos;
        this.yPos = yPos;
        this.moveableCam = moveableCam;
    }
}
