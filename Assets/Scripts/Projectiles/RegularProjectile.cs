using UnityEngine;

public class RegularProjectile : MonoBehaviour
{
    private GameObject Player;
    private ProjectileMovement movement;
    private float speed;

    private void Start()
    {
        movement = GetComponent<ProjectileMovement>();
        movement.LookAtPlayer(gameObject);
        speed = movement.speed;
    }

    private void Update()
    {
        movement.Move(gameObject, speed);
    }
}
