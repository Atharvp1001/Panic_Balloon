using UnityEngine;

public class BirdMovement : MonoBehaviour
{
    public Transform target;

    [Header("Movement")]
    public float moveSpeed = 1.5f;
    public float rotateSpeed = 360f; // degrees per second

    void Update()
    {
        if (target == null)
            return;

        FaceTarget();
        MoveTowardsTarget();
    }

    void FaceTarget()
    {
        Vector2 direction = target.position - transform.position;

        // -90f because sprite faces UP
        float targetAngle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        float angle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, targetAngle,rotateSpeed * Time.deltaTime);

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void MoveTowardsTarget()
    {
        transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
    }
}
