using System;
using System.Collections.Generic;
using UnityEngine;

public class MapMatrix
{
    // Singleton instance
    private static MapMatrix _instance;

    // Public property to access the Singleton instance
    public static MapMatrix Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("MapMatrix instance is not initialized. Ensure it is created before accessing.");
                return null;
            }
            return _instance;
        }
    }

    // Number of tries a map can be generated consecutively
    private const int MAX_TRIES = 1000;

    // Properties
    public float Treshold;      // Necessary weight for solid obstacle generation
    public float BaseWeight;    // Base weight of any tile
    public float Clustering;    // How grouped obstacles are
    public float Straightness;  // How linear obstacles should be
    public float ErrorInterval; // Error interval for randomness

    public bool RandomizeProperties; // If true, randomize Clustering, Straightness, and ErrorInterval

    // Width and height of the randomly generated grid
    public int width;
    public int height;

    public List<List<bool>> tileMap;
    private List<List<float>> weightMap;

    // Private constructor to prevent instantiation from outside
    private MapMatrix(int width, int height)
    {
        this.width = width;
        this.height = height;
        GenerateRandomMapMatrix();
    }

    // Static method to initialize the Singleton instance
    public static void Initialize(int width, int height)
    {
        if (_instance == null)
        {
            _instance = new MapMatrix(width, height);
        }
        else
        {
            Debug.LogWarning("MapMatrix is already initialized.");
        }
    }

    // Generate maps until there is one that connects all four corners
    public void GenerateRandomMapMatrix()
    {
        int tries = 0;

        do
        {
            InitializeTileMap();
            InitializeWeightMap();
            GenerateWeightMap();
            GenerateTileMap();

            tries++;
        } while (IsPathToCorners() is false && tries < MAX_TRIES);

        if (tries >= MAX_TRIES)
        {
            MakeConnectionPath();
        }
    }

    private void InitializeTileMap()
    {
        tileMap = new List<List<bool>>();
        for (int i = 0; i < height; i++)
        {
            List<bool> row = new List<bool>();
            for (int j = 0; j < width; j++)
            {
                row.Add(false);
            }
            tileMap.Add(row);
        }
    }

    private void InitializeWeightMap()
    {
        weightMap = new List<List<float>>();
        for (int i = 0; i < height; i++)
        {
            List<float> row = new List<float>();
            for (int j = 0; j < width; j++)
            {
                row.Add(0.0f);
            }
            weightMap.Add(row);
        }
    }

    private void GenerateWeightMap()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                weightMap[i][j] = CalculateWeight(i, j);
            }
        }
    }

    private void GenerateTileMap()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (weightMap[i][j] > Treshold)
                {
                    tileMap[i][j] = true;
                }
            }
        }
    }

    private float CalculateWeight(int x, int y)
    {
        if (IsAtCorner(x, y)) return 0.0f; // Every corner position is empty
        int neighbors = CountNeighbors(x, y); // Count the number of neighbors (for clustering)

        // A structure is 'straight' if it has no more than 2 neighbors
        int straight = neighbors <= 2 ? neighbors : 0;

        // Error interval for unpredictability
        float error = UnityEngine.Random.Range(-ErrorInterval, ErrorInterval);

        float weight = BaseWeight + neighbors * Clustering +
                       straight * Straightness + error;

        weight = Math.Clamp(weight, 0.0f, 1.0f);
        return weight;
    }

    private bool IsAtCorner(int x, int y)
    {
        return (x == 0 && y == 0) ||
               (x == 0 && y == width - 1) ||
               (x == height - 1 && y == 0) ||
               (x == height - 1 && y == width - 1);
    }

    private bool IsOutOfBounds(int x, int y)
    {
        return x < 0 || x >= height || y < 0 || y >= width;
    }

    private bool IsPathToCorners()
    {
        // Respective flags are true if player can reach them
        bool pathToTopRight = false;
        bool pathToBottomRight = false;
        bool pathToBottomLeft = false;

        // Lee's fill algorithm
        Stack<Vector2> path = new Stack<Vector2>();
        Dictionary<Vector2, bool> visited = new Dictionary<Vector2, bool>();
        path.Push(Vector2.zero);

        int[] d1 = { 0, -1, 0, 1 };
        int[] d2 = { 1, 0, -1, 0 };

        while (path.Count > 0)
        {
            Vector2 currentTile = path.Pop();
            if (visited.ContainsKey(currentTile)) continue;
            visited.Add(currentTile, true);

            // Update flags if there is a path to any of the corners
            if (currentTile.x == 0 && currentTile.y == width - 1) pathToTopRight = true;
            if (currentTile.x == height - 1 && currentTile.y == width - 1) pathToBottomRight = true;
            if (currentTile.x == height - 1 && currentTile.y == 0) pathToBottomLeft = true;

            // Push current tile's neighbors to the stack
            for (int i = 0; i < 4; i++)
            {
                int xi = d1[i] + (int)currentTile.x;
                int yi = d2[i] + (int)currentTile.y;

                // Go to empty tiles only
                if (!IsOutOfBounds(xi, yi) && tileMap[xi][yi] == false)
                {
                    Vector2 neighborTileCoords = new Vector2(xi, yi);
                    if (visited.ContainsKey(neighborTileCoords)) continue; // Skip already visited tiles
                    path.Push(neighborTileCoords);
                }
            }
        }

        return pathToTopRight && pathToBottomLeft && pathToBottomRight;
    }

    private int CountNeighbors(int x, int y)
    {
        int neighbors = 0;
        int[] d1 = { 0, -1, 0, 1 };
        int[] d2 = { 1, 0, -1, 0 };

        for (int i = 0; i < 4; i++)
        {
            int xi = d1[i] + x;
            int yi = d2[i] + y;

            // Out of bounds areas count as neighbors
            if (IsOutOfBounds(xi, yi))
            {
                neighbors++;
            }
            else if (!IsOutOfBounds(xi, yi) && weightMap[xi][yi] > Treshold)
            {
                neighbors++;
            }
        }

        return neighbors;
    }

    private void MakeConnectionPath()
    {
        // Generate two randomly generated paths along the diagonals
        Vector2Int firstHead = new Vector2Int(0, 0);
        Vector2Int secondHead = new Vector2Int(0, width - 1);

        // Generate first path
        while (firstHead.x < height && firstHead.y < width)
        {
            tileMap[firstHead.x][firstHead.y] = false;
            weightMap[firstHead.x][firstHead.y] = 0.0f;

            float randomVal = UnityEngine.Random.Range(0.0f, 1.0f);
            if (randomVal < 0.5) firstHead.x++;
            else firstHead.y++;
        }

        while (firstHead.x < height)
        {
            tileMap[firstHead.x][firstHead.y - 1] = false;
            weightMap[firstHead.x][firstHead.y - 1] = 0.0f;
            firstHead.x++;
        }

        while (firstHead.y < width)
        {
            tileMap[firstHead.x - 1][firstHead.y] = false;
            weightMap[firstHead.x - 1][firstHead.y] = 0.0f;
            firstHead.y++;
        }

        // Generate second path
        while (secondHead.x < height && secondHead.y >= 0)
        {
            tileMap[secondHead.x][secondHead.y] = false;
            weightMap[secondHead.x][secondHead.y] = 0.0f;

            float randomVal = UnityEngine.Random.Range(0.0f, 1.0f);
            if (randomVal < 0.5) secondHead.x++;
            else secondHead.y--;
        }

        while (secondHead.x < height)
        {
            tileMap[secondHead.x][secondHead.y + 1] = false;
            weightMap[secondHead.x][secondHead.y + 1] = 0.0f;
            secondHead.x++;
        }

        while (secondHead.y >= 0)
        {
            tileMap[secondHead.x - 1][secondHead.y] = false;
            weightMap[secondHead.x - 1][secondHead.y] = 0.0f;
            secondHead.y--;
        }
    }
}
