using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapGenerator : MonoBehaviour
{
    public Tilemap worldGrid;

    public BaseTile waterTile;
    public BaseTile sandTile;
    public BaseTile grassTile;
    public BaseTile forestTile;

    public int sizeX = 20;
    public int sizeY = 20;

    public Dictionary<string, List<string>> neighborRules = new Dictionary<string, List<string>>();

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
