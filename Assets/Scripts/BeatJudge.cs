using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BeatJudge : MonoBehaviour
{
    public float perfectPoint = 1f;
    [SerializeField] private float perfectTimeWindow = 1f;
    [SerializeField] private float greatTimeWindow = 0.1f;
    [SerializeField] private float missTimeWindow = 0.2f;

    [SerializeField] private Transform judgeCenter;
    [SerializeField] private LayerMask noteLayer;

    [SerializeField] private AudioClip hitSFX;

    private Dictionary<Direction, HoldNote> activeHoldNotes = new();

    enum Direction
    {
        Up = 0,
        Down = 1,
        Left = 2,
        Right = 3,
    }

    [System.Serializable]
    private class DirectionInput
    {
        public Direction direction;
        public KeyCode key1;
        public KeyCode key2;
    }

    [SerializeField] private List<DirectionInput> directionInputs = new List<DirectionInput>();

    private Dictionary<Direction, Vector3> directionVectors = new()
    {
        { Direction.Up, Vector3.up },
        { Direction.Down, Vector3.down },
        { Direction.Left, Vector3.left },
        { Direction.Right, Vector3.right },
    };

    void Update()
    {
        foreach (var input in directionInputs)
        {
            if (Input.GetKeyDown(input.key1) || Input.GetKeyDown(input.key2))
            {
                EvaluateNote(input.direction);
            }

            if (Input.GetKeyUp(input.key1) || Input.GetKeyUp(input.key2))
            {
                EvaluateHoldNote(input.direction);
            }
        }
    }

    void EvaluateNote(Direction dir)
    {
        Vector3 rayDir = directionVectors[dir];

        RaycastHit2D hit = Physics2D.Raycast(judgeCenter.position, rayDir, 10f, noteLayer);

        if (hit.collider != null)
        {
            if (hit.collider.gameObject.CompareTag("HoldNote"))
            {
                HoldNote hold;
                Transform parentTransform = hit.collider.gameObject.transform.parent;
                if (parentTransform != null)
                {
                    GameObject parent = parentTransform.gameObject;
                    hold = parentTransform.GetComponent<HoldNote>();
                    hold.isStopped = true;
                    activeHoldNotes.Add(dir, hold);
                    return;
                }
                return;
            }

            float distance = (hit.transform.position - judgeCenter.position).magnitude;
            float speed = hit.collider.gameObject.GetComponent<ProjectileMovement>().speed;
            string hitType = CalculateHit(distance, speed);
            RegisterHit(hitType);
            Destroy(hit.collider.gameObject);
            HitRegisterUI.Instance.RegisterHit(distance - 2f, 1.5f);
            HitAccuracyTracker.Instance.RegisterHit(hitType);
        }
    }

    private void EvaluateHoldNote(Direction dir)
    {
        activeHoldNotes.TryGetValue(dir, out HoldNote hold);
        if (hold != null)
        {
            float headDistance = (hold.head.transform.position - judgeCenter.position).magnitude;
            float tailDistance = (hold.tail.transform.position - judgeCenter.position).magnitude;
            float distance = (headDistance + tailDistance) / 2;
            float speed = hold.gameObject.GetComponent<ProjectileMovement>().speed;
            string hitType = CalculateHit(distance, speed);
            RegisterHit(hitType);
            Destroy(hold.gameObject);
            HitRegisterUI.Instance.RegisterHit(distance - 2f, 1.5f);
            HitAccuracyTracker.Instance.RegisterHit(hitType);
            activeHoldNotes.Remove(dir);
        }
    }

    private string CalculateHit(float distance, float speed)
    {
        float minPerfect = perfectPoint - perfectTimeWindow * speed;
        float maxPerfect = perfectPoint + perfectTimeWindow * speed;

        float minGreat = perfectPoint - greatTimeWindow * speed;
        float maxGreat = perfectPoint + greatTimeWindow * speed;

        float minMiss = perfectPoint - missTimeWindow * speed;
        float maxMiss = perfectPoint + missTimeWindow * speed;

        bool isInsidePerfectRange = distance >= minPerfect && distance <= maxPerfect;
        bool isInsideGreatRange = (distance >= minGreat && distance < minPerfect) || (distance > maxPerfect && distance <= maxGreat);
        bool isInsideMissRange = (distance >= minMiss && distance < minGreat) || (distance > maxGreat && distance <= maxMiss);

        Debug.Log($"Distance: {distance}, PerfectRange: [{minPerfect}, {maxPerfect}], GreatRange: [{minGreat}, {maxGreat}], MissRange: [{minMiss}, {maxMiss}]");


        if (isInsidePerfectRange)
        {
            return "Perfect";
        }
        else if (isInsideGreatRange)
        {
            return "Great";
        }
        else if (isInsideMissRange)
        {
            return "Miss";
        }
        return "Miss";
    }

    private void RegisterHit(string quality)
    {
        if(quality == "Miss")
        {
            GameObject.FindWithTag("Player").GetComponent<PlayerScript>().TakeDamage(10);
        }
        else
        {
            GameObject.FindWithTag("Player").GetComponent<PlayerScript>().TakeDamage(-5);
        }
        Debug.Log(quality);
        SFXManager.Instance.PlaySFX(hitSFX, transform, SFXManager.Instance.SFXVolume);
    }

    void OnDrawGizmos()
    {
        if (judgeCenter == null) return;

        Color perfectColor = Color.green;
        Color greatColor = Color.yellow;
        Color missColor = Color.red;

        Vector3[] directions = { Vector3.up, Vector3.down, Vector3.left, Vector3.right };

        foreach (Vector3 dir in directions)
        {
            Vector3 basePos = judgeCenter.position + dir * perfectPoint;

            // Miss Zone
            Gizmos.color = missColor;
            Gizmos.DrawWireSphere(basePos, missTimeWindow);

            // Great Zone
            Gizmos.color = greatColor;
            Gizmos.DrawWireSphere(basePos, greatTimeWindow);

            // Perfect Zone
            Gizmos.color = perfectColor;
            Gizmos.DrawWireSphere(basePos, perfectTimeWindow);
        }

        Gizmos.color = Color.white;
        float rayLength = perfectPoint + missTimeWindow;
        Gizmos.DrawLine(judgeCenter.position, judgeCenter.position + Vector3.up * rayLength);
        Gizmos.DrawLine(judgeCenter.position, judgeCenter.position + Vector3.down * rayLength);
        Gizmos.DrawLine(judgeCenter.position, judgeCenter.position + Vector3.left * rayLength);
        Gizmos.DrawLine(judgeCenter.position, judgeCenter.position + Vector3.right * rayLength);
    }
}
