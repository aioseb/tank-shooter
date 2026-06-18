using UnityEngine;

public class Tank : MonoBehaviour
{
    [SerializeField] private float speed = 8.0f;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private GameObject cannon;
    [SerializeField] private Bullet bullet;
    [SerializeField] private GameObject bulletPosition;
    [SerializeField] private float fireRate;

    private float nextFireTime; // Next time the tank is able to shoot

    public void Awake()
    {
        nextFireTime = Time.time;
    }

    // Move tank towards given direction
    public void Move(Vector2 direction)
    {
        Vector3 newDirection = new Vector3(direction.x, 0.0f, direction.y);
        Vector3 moveDirection = newDirection * speed * Time.deltaTime;
        if (direction != Vector2.zero)
        {
            transform.forward = Vector3.Slerp(transform.forward, newDirection, 7.0f * Time.deltaTime);
        }
        characterController.Move(moveDirection);
    }

    // Rotate cannon towards given direction
    public void RotateCannon(Vector2 direction)
    {
        Vector3 newDirection = new Vector3(direction.x, 0.0f, direction.y);
        Vector3 rotateDirection = Quaternion.AngleAxis(-90.0f, Vector3.up) * newDirection;
        cannon.transform.forward = rotateDirection;
    }

    // Shoot a 'Bullet' from the cannon barrel
    public void Shoot()
    {
        if (nextFireTime < Time.time)
        {
            nextFireTime = Time.time + 1.0f / fireRate;
            Instantiate(bullet, bulletPosition.transform.position, bulletPosition.transform.rotation);
        }
    }

    // Returns tank's position on grid map
    public Vector2Int GetPosition()
    {
        if (this != null)
        {
            float gridX = -(transform.position.z - 9) / 2 + 0.5f;
            float gridY = (transform.position.x + 13) / 2 + 0.5f;
            return new Vector2Int((int)gridX, (int)gridY);
        }
        return new Vector2Int(-1, -1);
    }
}
