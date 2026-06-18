using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateRandomMapMenu : MonoBehaviour
{
    [SerializeField] private MapGenerator mapGenerator;
    private const float REFRESH_RATE = 1.0f;
    private float nextRefreshTime = 1.0f;
    
    // Update is called once per frame
    void Update()
    {
        if(nextRefreshTime < Time.time)
        {
            mapGenerator.LoadMap();
            nextRefreshTime = Time.time + REFRESH_RATE;
        }
    }
}
