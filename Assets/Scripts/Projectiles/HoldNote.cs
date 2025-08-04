using UnityEngine;

public class HoldNote : MonoBehaviour
{
    private LineRenderer line;
    public GameObject head;
    public GameObject tail;
    public bool isStopped;

    private float speed;
    private ProjectileMovement movement;

    private void Start()
    {
        movement = GetComponent<ProjectileMovement>();
        movement.LookAtPlayer(gameObject);
        speed = movement.speed;
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
    }

    private void Update()
    {
        if (!isStopped)
        {
            movement.Move(head, speed);
        }
        movement.Move(tail, speed);
        line.SetPosition(0, tail.transform.position);
        line.SetPosition(1, head.transform.position);
    }
}
