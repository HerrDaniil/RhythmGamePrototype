using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class ShieldControl : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 360f;
    [SerializeField] private float targetAngle;

    private float Horizontal;
    private float Vertical;

    enum Direction
    {
        Up,
        Down,
        Left,
        Right,
    }

    private void Update()
    {
        Horizontal = Input.GetAxisRaw("Horizontal");
        Vertical = Input.GetAxisRaw("Vertical");

        if (Horizontal != 0)
        {
            if (Horizontal == -1)
            {
                SetDirection(Direction.Left);
            }
            else
            {
                SetDirection(Direction.Right);
            }
        }
        if (Vertical != 0)
        {
            if (Vertical == -1) 
            {
                SetDirection(Direction.Down);
            }
            else
            {
                SetDirection(Direction.Up);
            }
        }


        float currentAngle = transform.eulerAngles.z;
        float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, rotationSpeed * Time.deltaTime / 360f);
        transform.rotation = Quaternion.Euler(0, 0, newAngle);
    }

    private void SetDirection(Direction dir)
    {
        switch (dir)
        {
            case Direction.Up:
                targetAngle = 180f; break;
            case Direction.Down:
                targetAngle = 0f; break;
            case Direction.Left:
                targetAngle = -90f; break;
            case Direction.Right:
                targetAngle = 90f; break;
        }
    }

}
