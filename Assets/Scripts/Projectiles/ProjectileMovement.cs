using UnityEngine;

public class ProjectileMovement : MonoBehaviour
{
    public float speed;

    [SerializeField] private bool isTricky = false;

    private GameObject player;
    private Vector3 direction;

    public void LookAtPlayer(GameObject obj)
    {
        player = GameObject.FindWithTag("Player");
        direction = (player.transform.position - obj.transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        obj.transform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
    }

    public void Move(GameObject obj, float speed)
    {
        obj.transform.position += direction * speed * Time.deltaTime;

        if(isTricky)
        {
            float distance = (player.transform.position - obj.transform.position).magnitude;

            if(distance < 5f)
            {
                isTricky = false;
                obj.transform.position = new Vector3(-obj.transform.position.x, -obj.transform.position.y, 0f);
                LookAtPlayer(obj);
            }
        }
    }

    public void CalculateSpeed(Vector3 startPos, Vector3 hitPos, float travelTime)
    {
        speed = (startPos - hitPos).magnitude / (travelTime / 1000f);
    }
}