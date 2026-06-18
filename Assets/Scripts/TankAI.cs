using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.AI;
using UnityEngine.InputSystem;

public class TankAI : MonoBehaviour
{
    private enum State { Idle, Patrol, Seek, Attack };
    [SerializeField] private Tank thisTank;
    [SerializeField] private bool ControlledByMouse = false;

    private State state = State.Idle;
    private float stateTimer = 2.0f;
    private float stateTimerErrorInterval = 1.0f;

    private float stateAttackIdleTime = 2.0f;
    private float stateAttackTimer;

    private float aimTime = 0.7f;
    private float shootTime = 0.0f;

    private int width = 14;
    private int height = 8;

    private Tank tankTarget;
    private Vector2Int tileTarget;
    private float seekRange = 6.0f;

    private int minimumDistance = 7;
    private float minimumDistanceTanks = 2.1f;

    private const int MAX_TRIES = 1000;

    private AStarPathFinding pathFinder;
    public List<Vector2Int> path;

    private void Awake()
    {
        pathFinder = new AStarPathFinding();
        tileTarget = Vector2Int.zero;
        path = new List<Vector2Int>();
    }

    private void Update()
    {
        if (!ControlledByMouse)
        {
            switch (state)
            {
                case State.Idle:
                    IdleUpdate();
                    break;
                case State.Patrol:
                    PatrolUpdate();
                    break;
                case State.Seek:
                    SeekUpdate();
                    break;
                case State.Attack:
                    AttackUpdate();
                    break;
            }
        }

        // For debugging purposes only
        // Works only if ControlByMouse is on
        if (Input.GetMouseButtonDown(0))
        {
            MoveToMouse();
        }

        TransitionState();
        FollowPath();
    }

    // Tank staying in position
    private void IdleUpdate()
    {
        tileTarget = new Vector2Int(-1, -1);
        tankTarget = null;
        path.Clear();
    }

    // Tank roaming the map
    private void PatrolUpdate()
    {
        int tries = 0;

        // Search for an accessible random location
        if (path.Count == 0 && tries < MAX_TRIES)
        {
            Vector2Int tankPos = TankGridPosition();
            do
            {
                int targetX = Random.Range(0, height);
                int targetY = Random.Range(0, width);
                tileTarget = new Vector2Int(targetX, targetY);
                path = pathFinder.FindPath(tankPos, tileTarget, MapMatrix.Instance.tileMap);

                // Ignore a null path
                if (path == null)
                {
                    path = new List<Vector2Int>();
                    tries++;
                }
            }
            while (path.Count < minimumDistance);
        }

        if (tries >= MAX_TRIES)
        {
            state = State.Idle;
        }
    }

    private void SeekUpdate()
    {
        if (tankTarget == null || !TankList.Instance.tankList.Contains(tankTarget))
        {
            tankTarget = GetNearestTank();
            if (tankTarget == null)
            {
                state = State.Idle;
                return;
            }
        }

        // Update path to moving target
        var start = TankGridPosition();
        var targetPos = tankTarget.GetPosition();
        path = pathFinder.FindPath(start, targetPos, MapMatrix.Instance.tileMap) ?? new List<Vector2Int>();
    }

    // Tank attacking other tanks
    private void AttackUpdate()
    {
        if(tankTarget == null)
        {
            state = State.Idle;
            return;
        }

        Vector3 myWorld = transform.position;
        Vector3 targetWorld = tankTarget.transform.position;
        Vector3 dir = (targetWorld - myWorld).normalized;
        Vector2 dir2D = new Vector2(dir.x, dir.z);
        thisTank.RotateCannon(dir2D);

        if (Time.time >= shootTime)
        {
            thisTank.Shoot();
            shootTime = Time.time + Random.Range(0.7f, aimTime);
        }
    }

    // Transition from one state to another
    private void TransitionState()
    {
        if (ControlledByMouse) return;

        Tank nearest = GetNearestTank();
        bool los = lineOfSight(nearest);

        if(nearest == null)
        {
            state = State.Patrol;
            return;
        }

        if (Vector2.Distance(TankGridPosition(), nearest.GetPosition()) < minimumDistanceTanks && los)
        {
            path.Clear();
        }

        if (Vector2.Distance(transform.position, ConvertGridToWorldPosition(tileTarget)) < 0.5f)
        {
            state = State.Idle;
            stateTimer = Time.time + 2.0f + Random.Range(-stateTimerErrorInterval, stateTimerErrorInterval);
        }

        if (state == State.Idle && state != State.Seek && state != State.Attack && stateTimer < Time.time && state == State.Idle)
        {
            state = State.Patrol;
        }

        // Start seeking other tanks when they are at a certain range
        if(state != State.Attack && Vector2.Distance(nearest.GetPosition(), TankGridPosition()) < seekRange)
        {
            state = State.Seek;
            tankTarget = nearest;
        }
        else if(tankTarget != null)
        {
            state = State.Patrol;
            tankTarget = null;
        }

        // Start attacking when line of sight to the nearest tank is clear
        if(los is true)
        {
            state = State.Attack;
            tankTarget = nearest;

            if (shootTime == 0.0f || Time.time > shootTime)
            {
                shootTime = Time.time + Random.Range(0.0f, 1.0f) + aimTime;
            }

            // When tank is at destination, wait a bit and then seek again
            if (Vector2.Distance(transform.position, ConvertGridToWorldPosition(tileTarget)) < 0.5f)
            {
                if (stateAttackTimer < Time.time)
                {
                    state = State.Seek;
                }
            }
            else
            {
                stateAttackTimer = Time.time + stateAttackIdleTime;
            }
        }
        else if (los is false && tankTarget != null)
        {
            state = State.Seek;
            shootTime = 0.0f;
        }
    }

    // Follow path
    private void FollowPath()
    {
        if (path == null || path.Count == 0) return;
        Vector3 targetWorldPos = ConvertGridToWorldPosition(path[0]);
        Vector2 targetPos = new Vector2(targetWorldPos.x, targetWorldPos.z);
        Vector2 tankPos = new Vector2(transform.position.x, transform.position.z);

        Vector2 direction = targetPos - tankPos ;
        direction = direction.normalized;

        thisTank.Move(direction);

        if (Vector2.Distance(targetPos, tankPos) < 0.5f)
        {
            path.RemoveAt(0);
        }
    }

    // Convert 2D position to 3D world coordinates
    private Vector3 ConvertGridToWorldPosition(Vector2 position)
    {
        // Normalize given coordinates to:
        // x : [0, 8]  -> [9, -7]
        // y : [0, 14] -> [-13, 15]
        float worldZ = -position.x * 2 + 11;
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

    // Returns tank's 2D coordinates on the grid
    private Vector2Int TankGridPosition()
    {
        float tankGridX = -(transform.position.z - 9) / 2 + 0.5f;
        float tankGridY = (transform.position.x + 13) / 2 + 0.5f;
        Vector2Int tankPos = new Vector2Int((int)tankGridX, (int)tankGridY);
        return tankPos;
    }

    // Move tank towards mouse position on click
    public void MoveToMouse()
    {
        if (!ControlledByMouse)
        {
            return;
        }

        Vector2Int mousePos = ConvertScreenToGridPosition();
        Vector2Int tankPos = TankGridPosition();

        path = pathFinder.FindPath(tankPos, mousePos, MapMatrix.Instance.tileMap);
    }

    // Return nearest tank
    private Tank GetNearestTank()
    {
        // Find the nearest tank (excluding self)
        float minDist = float.MaxValue;
        Tank nearest = null;
        Vector2Int myPos = TankGridPosition();

        foreach (var tank in TankList.Instance.tankList)
        {
            if (tank == thisTank) continue;
            float dist = Vector2Int.Distance(myPos, tank.GetPosition());
            if (dist < minDist)
            {
                minDist = dist;
                nearest = tank;
            }
        }

        return nearest;
    }

    // Check if there is a visible line of sight to the given tank
    private bool lineOfSight(Tank tank)
    {
        if (tank == null)
        {
            return false;
        }

        Vector3 myPos = (transform.position + Vector3.up * 0.8f) - transform.forward * 0.1f;
        Vector3 targetPos = tank.transform.position + Vector3.up * 0.8f;
        Vector3 dir = targetPos - myPos;
        RaycastHit[] hits = Physics.RaycastAll(myPos, dir.normalized, dir.magnitude);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.tag == "Wall")
            {
                return false;        
            }
        }

        return true;
    }
}
