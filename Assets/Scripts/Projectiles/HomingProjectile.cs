using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    [SerializeField] private float projectileSpeed;

    private GameObject Player;
    private Vector3 direction;

    private bool isHomable = true;

    private void Start()
    {
        Player = GameObject.FindWithTag("Player");
        direction = (Player.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
    }

    private void Update()
    {
        transform.position += direction * projectileSpeed * Time.deltaTime;

        if (isHomable)
        {
            float distance = (Player.transform.position - transform.position).magnitude;
            if(distance <= 3f)
            {
                isHomable = false;
                transform.position = new Vector3(-transform.position.x, -transform.position.y, 0f);
                direction = (Player.transform.position - transform.position).normalized;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
            }
        }
    }
}
