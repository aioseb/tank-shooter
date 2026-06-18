using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameAreaPathFind : MonoBehaviour
{
    private AStarPathFinding pathFinder;
    [SerializeField] private Transform pathWall;
    [SerializeField] private Transform tank;
    [SerializeField] private TankAI tankAI;

    private const int minX = 0;
    private const int maxX = 10;
    private const int minY = 0;
    private const int maxY = 16;

    private Vector2Int start = new Vector2Int(0, 0);
    private Vector2Int end = new Vector2Int(0, 0);
    private List<Vector2Int> path = new List<Vector2Int>();

    void Start()
    {
        VisualizePath();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            start = ConvertScreenToGridPosition();

            float tankGridX = -(tank.position.z - 9) / 2 + 0.5f;
            float tankGridY = (tank.position.x + 13) / 2 + 0.5f;
            end = new Vector2Int((int)tankGridX, (int)tankGridY);

            tankAI.MoveToMouse();
            path = tankAI.path;

            VisualizePath();
        }
    }

    private void VisualizePath()
    {
        RemovePathWalls();
        LoadPath();
    }

    // Load path visualiser
    public void LoadPath()
    {
        if(path is null)
        {
            Debug.Log("No path has been found");
            return;
        }

        foreach(Vector2Int pos in path)
        {
            InstantiateObstacle(pos);
        }
        InstantiateObstacle(start + Vector2Int.one);
        InstantiateObstacle(end + Vector2Int.one);
    }

    // Instantiate prefab at given coordinates
    private void InstantiateObstacle(Vector2 coordinates)
    {
        if (!IsInBounds(coordinates)) return;
        Vector3 spawnPosition = ConvertGridToWorldPosition(coordinates);
        Instantiate(pathWall, spawnPosition, Quaternion.identity);
    }

    // Set start position with left click

    // Convert 2D position to 3D world coordinates
    private Vector3 ConvertGridToWorldPosition(Vector2 position)
    {
        // Normalize given coordinates to:
        // x : [0, 10] -> [11, -9]
        // y : [0, 16] -> [-15, 17]
        float worldZ = -(position.x * 2 - 11);
        float worldX = position.y * 2 - 15;
        return new Vector3(worldX, 0.0f, worldZ);
    }

    // Convert screen position to 2D position
    private Vector2Int ConvertScreenToGridPosition()
    {
        Vector2 mousePos = Mouse.current.position.value;
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(mousePos.x, mousePos.y, 0.0f));

        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        groundPlane.Translate(new Vector3(0.0f, 0.0f, 0.0f));

        Vector2 coords = new Vector2();
        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 targetPoint = ray.GetPoint(distance);
            coords = new Vector2(targetPoint.x, targetPoint.z);
        }
        else
        {
            return Vector2Int.zero;
        }

        // Normalize coords position to:
        // x : [9, -7]   -> [0, 8]
        // y : [-13, 15] -> [0, 14]
        float gridX = -(coords.y - 9) / 2 + 0.5f;
        float gridY = (coords.x + 13) / 2 + 0.5f;

        return new Vector2Int((int)gridX, (int)gridY);
    }

    // Check if given position is within game area bounds
    private bool IsInBounds(Vector2 position)
    {
        if (position.x < minX || position.x > maxX) return false;
        if (position.y < minY || position.y > maxY) return false;
        return true;
    }

    // Remove all existing path walls
    private void RemovePathWalls()
    {
        GameObject[] walls = GameObject.FindGameObjectsWithTag("PathWall");

        foreach (GameObject wall in walls)
        {
            Destroy(wall);
        }
    }
}
