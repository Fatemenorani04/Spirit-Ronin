using UnityEngine;

public class GhostMover : MonoBehaviour
{
    public Transform target;
    public float speed = 3f;
    public float reachDistance = 0.2f;

    GhostController controller;

    void Awake()
    {
        controller = GetComponent<GhostController>();
    }

    void Update()
    {
        if (target == null) return;
        if (controller != null && controller.IsResolved()) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) <= reachDistance)
        {
            ReachedCenter();
        }
    }

    void ReachedCenter()
    {
        if (controller != null && controller.IsResolved()) return;

        if (controller != null && controller.ghostType == GhostType.Bad)
        {
            GameManager.Instance.LoseLife(1);
        }

        Destroy(gameObject);
    }
}
