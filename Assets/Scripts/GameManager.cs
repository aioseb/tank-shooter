using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int maxX = 9;
    private int maxY = 15;

    private void Awake()
    {
        MapMatrix.Initialize(maxY, maxX);
    }
}
