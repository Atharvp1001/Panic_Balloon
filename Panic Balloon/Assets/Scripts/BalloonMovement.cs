using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class BalloonMovement : MonoBehaviour
{
    [Header("Movement")]
    public float MoveSpeed = 10f;

    [Header("Tilt")]
    public float maxTilt = 12f;
    public float tiltSmooth = 8f;

    Camera cam;
    Vector2 targetPos;
    Vector2 lastPos;
    Vector2 lastTouchPos;
    bool touching;

    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main;
        lastPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
        ApplyTilt();
    }

    void HandleInput()
    {
        if(Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            Vector2 touchWorldPos = cam.ScreenToWorldPoint(touch.position);

            if(touch.phase == TouchPhase.Began)
            {
                lastTouchPos = touchWorldPos;
                touching = true;
            }
            else if(touch.phase == TouchPhase.Moved)
            {
                Vector2 delta = touchWorldPos - lastTouchPos;

                transform.position += (Vector3)(delta * MoveSpeed);

                lastTouchPos = touchWorldPos;
            }
            else
            {
                touching = false;
            }
        }
    }

    void ApplyTilt()
    {
        float deltaX = transform.position.x - lastPos.x;

        float targetTilt = -deltaX * maxTilt * 100f;
        targetTilt = Mathf.Clamp(targetTilt, -maxTilt, maxTilt);

        float tilt = Mathf.LerpAngle(transform.eulerAngles.z, targetTilt, tiltSmooth * Time.deltaTime);

        transform.rotation = Quaternion.Euler(0, 0, tilt);

        lastPos = transform.position;
    }
}
