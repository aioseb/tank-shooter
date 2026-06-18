using System.Collections.Generic;
using UnityEngine;

public class TankList : MonoBehaviour
{
    public static TankList Instance { get; private set; }

    public List<Tank> tankList { get; private set; } = new List<Tank>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        RefreshTankList();
    }

    // Call this to refresh the list of tanks in the scene
    public void RefreshTankList()
    {
        tankList.Clear();
        tankList.AddRange(GameObject.FindObjectsOfType<Tank>());
    }
}