using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeafObstacle : MonoBehaviour
{
    [Header("Movement")]
    public float minSpeed = 1f;
    public float maxSpeed = 3f;

    [Header("U Shape Movement")]
    public float curveStrength = 0.5f;
    public float curveSpeed = 1.5f;

    [Header("Lifetime")]
    public float lifeTime = 5f;

    [HideInInspector]
    public Vector2 moveDirection;

    private float speed;
    private float timeOffset;

    // Start is called before the first frame update
    void Start()
    {
        speed = Random.Range(minSpeed, maxSpeed);
        timeOffset = Random.Range(0f, 10f);

        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 movement = moveDirection * speed;

        float curve = Mathf.Sin(Time.time * curveSpeed + timeOffset) * curveStrength;
        movement.y += curve;

        transform.position += (Vector3)(movement * Time.deltaTime);
    }
}
