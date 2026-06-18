using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [SerializeField] private Transform solidObstacle;

    // Map generation properties
    public float Treshold;      // Necessary weight for solid obstacle generation
    public float BaseWeight;    // Base weight of any tile
    public float Clustering;    // How grouped obstacles are
    public float Straightness;  // How liniar obstacles should be
    public float ErrorInterval; // Error interval for randomness

    public MapMatrix mapMatrix;

    private const int minX = 0;
    private const int maxX = 10;
    private const int minY = 0;
    private const int maxY = 16;

    public void Awake()
    {
        LoadMap();
    }

    // Instantiates a solidObstacle object at coordinates x, y in game area
    // x : [0, 10] and y : [0, 16]
    // x : [1, 9] and y : [1, 15] - game area
    private void InstantiateObstacle(Vector2 coordinates)
    {
        if (!IsInBounds(coordinates)) return;
        Vector3 spawnPosition = ConvertGridToWorldPosition(coordinates);
        Instantiate(solidObstacle, spawnPosition, Quaternion.identity);
    }

    public void LoadMap()
    {
        RemoveWalls();
        InitializeMapMatrix();
        GenerateBorders();
        GenerateGameMap();
    }

    // Generate borders of the game area
    private void GenerateBorders()
    {
        // Generate top and bottom borders
        for (float y = minY; y <= maxY; y++)
        {
            InstantiateObstacle(new Vector2(minX, y));
            InstantiateObstacle(new Vector2(maxX, y));
        }

        // Generate left and right borders
        for (float x = minX; x <= maxX; x++)
        {
            InstantiateObstacle(new Vector2(x, minY));
            InstantiateObstacle(new Vector2(x, maxY));
        }
    }

    // Generate game map
    private void GenerateGameMap()
    {
        for(int i = 0; i < MapMatrix.Instance.tileMap.Count; i++)
        {
            for (int j = 0; j < MapMatrix.Instance.tileMap[0].Count; j++)
            {
                if (MapMatrix.Instance.tileMap[i][j] == true)
                {
                    InstantiateObstacle(new Vector2(i + 1, j + 1));
                }
            } 
        }
    }

    // Convert 2D position to 3D world coordinates
    private Vector3 ConvertGridToWorldPosition(Vector2 position)
    {
        // Normalize given coordinates to:
        // x : [0, 10]  -> [11, -9]
        // y : [0, 16] -> [-15, 17]
        float worldZ = -(position.x * 2 - 11);
        float worldX = position.y * 2 - 15;
        return new Vector3(worldX, 0.0f, worldZ);
    }

    // Check if given position is within game area bounds
    private bool IsInBounds(Vector2 position)
    {
        if (position.x < minX || position.x > maxX) return false;
        if (position.y < minY || position.y > maxY) return false;
        return true;
    }

    // Initialize map matrix
    private void InitializeMapMatrix()
    {
        MapMatrix.Instance.Treshold = Treshold;      
        MapMatrix.Instance.BaseWeight = BaseWeight;    
        MapMatrix.Instance.Clustering = Clustering;   
        MapMatrix.Instance.Straightness = Straightness;  
        MapMatrix.Instance.ErrorInterval = ErrorInterval;

        MapMatrix.Instance.GenerateRandomMapMatrix();
    }

    // Remove all existing walls
    private void RemoveWalls()
    {
        GameObject[] walls = GameObject.FindGameObjectsWithTag("Wall");

        foreach(GameObject wall in walls){
            Destroy(wall);
        }
    }
}
