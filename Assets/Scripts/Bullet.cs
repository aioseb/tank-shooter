using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    private bool isActive = false;    // If bullet is active, then it is able to destroy other tanks
    private float inactiveTime;

    public void Awake()
    {
        inactiveTime = Time.time + 0.05f;
    }

    public void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Tank") && isActive)
        {
            TankList.Instance.RefreshTankList();
            GameObject parent = collision.transform.root.gameObject;
            Destroy(parent);
        }      
        Destroy(gameObject);
    }

    // Move the bullet along its direction
    private void Update()
    {
        if(inactiveTime < Time.time)
        {
            isActive = true;  // Bullet becomes active after a short period of time
        }

        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
