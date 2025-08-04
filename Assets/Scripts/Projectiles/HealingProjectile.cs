using UnityEngine;

public class HealingProjectile : MonoBehaviour
{
    [SerializeField] private float projectileSpeed;

    private GameObject Player;
    private Vector3 direction;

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
    }
}
