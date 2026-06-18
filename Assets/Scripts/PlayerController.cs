using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Tank player;
    [SerializeField] private PlayerInput playerInput;

    private void Awake()
    {
        playerInput = new PlayerInput();
        playerInput.Enable();
    }

    // Get rotation towards mouse cursor relative to gameObject's position
    private Vector2 RotateTowardsMouse()
    {
        Vector2 mousePos = Mouse.current.position.value;
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(mousePos.x, mousePos.y, 0.0f));
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        groundPlane.Translate(new Vector3(0.0f, -0.7f, 0.0f));

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 targetPoint = ray.GetPoint(distance);
            Vector3 direction = (targetPoint - transform.position).normalized;
            direction.y = 0.0f;
            return new Vector2(direction.x, direction.z);
        }

        return Vector2.zero;
    }

    // Get input coordinates
    public Vector2 GetMovingDirection()
    {
        Vector2 movingDirection = playerInput.Player.Move.ReadValue<Vector2>();
        return movingDirection;
    }

    void Update()
    {
        player.Move(GetMovingDirection());
        player.RotateCannon(RotateTowardsMouse());

        if (Mouse.current.leftButton.isPressed)
        {
            player.Shoot();
        }
    }
}
