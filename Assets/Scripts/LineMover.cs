using System.Collections;
using UnityEngine;

public class LineMover : MonoBehaviour
{
    [Header("Waypoints")]
    public Transform pointA;
    public Transform pointB;

    [Header("Motion")]
    public float speed = 2f;          // Units pro Sekunde
    public float waitAtA = 0f;        // Verweilen an A
    public float waitAtB = 0f;        // Verweilen an B
    public bool startAtB = false;     // Startposition am Ende?
    public float snapDistance = 0.01f;// Ab wann "angekommen"

    Transform target;
    bool waiting;

    void Awake()
    {
        if (!pointA || !pointB)
        {
            Debug.LogError("[SimplePingPongMover] Bitte pointA und pointB zuweisen.");
            enabled = false;
            return;
        }

        if (startAtB)
        {
            transform.position = pointB.position;
            target = pointA;
        }
        else
        {
            transform.position = pointA.position;
            target = pointB;
        }
    }

    void Update()
    {
        if (waiting) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) <= snapDistance)
        {
            transform.position = target.position; // sauber snappen
            float wait = (target == pointA) ? waitAtA : waitAtB;
            StartCoroutine(WaitAndFlip(wait));
        }
    }

    IEnumerator WaitAndFlip(float wait)
    {
        waiting = true;
        if (wait > 0f) yield return new WaitForSeconds(wait);
        target = (target == pointA) ? pointB : pointA;
        waiting = false;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (pointA && pointB)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(pointA.position, pointB.position);
            Gizmos.DrawWireSphere(pointA.position, 0.08f);
            Gizmos.DrawWireSphere(pointB.position, 0.08f);
        }
    }
#endif
}
