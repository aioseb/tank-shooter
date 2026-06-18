using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;

public class AStarPathFinding
{
    class Node
    {
        public Vector2Int pos;
        public Node parent;
        public int f = int.MaxValue;   // g + h
        public int g;   // Distance between start and pos
        public int h;   // Heuristic value
    }

    // Finds the path of empty nodes between start and end positions
    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int end, List<List<bool>> matrix)
    {
        if (matrix[start.x][start.y] is true)
        {
            return null;    // Cannot start from a solid object
        }

        if (matrix[end.x][end.y] is true)
        {
            return null;    // Cannot arrive at a solid object
        }

        List<Node> openList = new List<Node>();
        List<Node> closedList = new List<Node>();

        Node startNode = new Node();
        startNode.pos = start;
        startNode.parent = null;
        startNode.f = 0;
        startNode.h = heuristic(start, end);
        startNode.f = startNode.g + startNode.h;

        openList.Add(startNode);
        while(openList.Count > 0)
        {
            Node currentNode = new Node();
            currentNode = GetLowestF(openList);
            openList.Remove(currentNode);

            List<Node> neighbours = GetNeighbours(currentNode, end, matrix);
            
            foreach(Node neighbour in neighbours)
            {
                if(closedList.Exists(n => n.pos == neighbour.pos))
                {
                    continue;
                }

                if(neighbour.pos == end)
                {
                    return ReconstructPath(neighbour);
                }

                Node existing = openList.Find(n => n.pos == neighbour.pos);
                
                if(existing == null)
                {
                    openList.Add(neighbour);
                }
                else if(neighbour.f < existing.f)
                {
                    existing.g = neighbour.g;
                    existing.h = neighbour.h;
                    existing.f = neighbour.f;
                    existing.parent = neighbour.parent;
                }
            }

            closedList.Add(currentNode);
        }

        return null;
    }

    // Heuristic function for the A* algorithm
    private int heuristic(Vector2Int pos, Vector2Int end)
    {
        return Math.Abs(pos.x - end.x) + Math.Abs(pos.y - end.y);
    }

    // Returns the node with the lowest 'f' value in nodeList
    private Node GetLowestF(List<Node> nodeList)
    {
        Node answerNode = nodeList[0];
        for (int i = 1; i < nodeList.Count; i++)
        {
            if (nodeList[i].f < answerNode.f)
                answerNode = nodeList[i];
        }
        return answerNode;
    }

    // Reconstruct result path
    private List<Vector2Int> ReconstructPath(Node currentNode)
    {
        List<Vector2Int> path = new List<Vector2Int>();

        while(currentNode != null)
        {
            path.Add(new Vector2Int(currentNode.pos.x + 1, currentNode.pos.y + 1));
            currentNode = currentNode.parent;
        }

        path.RemoveAt(path.Count - 1);
        path.Reverse();
        return path;
    }

    // Returns empty neighbours of the given node
    private List<Node> GetNeighbours(Node parent, Vector2Int endPos, List<List<bool>> matrix)
    {
        List<Node> neighbours = new List<Node>();

        int[] di = { 0, -1, 0, 1 };
        int[] dj = { 1, 0, -1, 0 };

        for(int index = 0; index < 4; index++)
        {
            int vi = parent.pos.x + di[index];
            int vj = parent.pos.y + dj[index];

            // Skip if coordinates are out of bounds
            if (vi < 0 || vi >= matrix.Count) continue;
            if (vj < 0 || vj >= matrix[0].Count) continue;
            if (matrix[vi][vj] == true) continue;   // Skip solid tiles

            // Calculate neighbour info
            Node neighbour = new Node();
            neighbour.pos = new Vector2Int(vi, vj);
            neighbour.parent = parent;
            neighbour.g = parent.g + 1;
            neighbour.h = heuristic(neighbour.pos, endPos);
            neighbour.f = neighbour.g + neighbour.h;

            neighbours.Add(neighbour);
        }

        return neighbours;
    }
}
