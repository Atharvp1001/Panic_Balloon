using UnityEngine;
using UnityEngine.EventSystems;

public class BalloonMovement : MonoBehaviour
{
    [Header("Swipe Movement")]
    public float startMoveSpeed = 2.5f;
    public float maxMoveSpeed = 3.5f;
    public float speedIncreaseRate = 0.1f;
    public float minSwipeDistance = 0.25f;

    [Header("Tilt")]
    public float maxTilt = 10f;
    public float tiltSmooth = 2f;

    Camera cam;

    Vector2 swipeStartPos;
    Vector2 moveDirection;
    Vector2 lastPos;

    float currentMoveSpeed;
    bool isMoving;

    void Start()
    {
        cam = Camera.main;
        lastPos = transform.position;
        currentMoveSpeed = startMoveSpeed;
    }

    void Update()
    {
        HandleInput();
        IncreaseBalloonSpeed();
        MoveBalloon();
        ApplyTilt();
    }

    void HandleInput()
    {
        if(Input.touchCount == 0)
        {
            return;
        }

        Touch touch = Input.GetTouch(0);
        Vector2 touchWorldPos = cam.ScreenToWorldPoint(touch.position);

        if (touch.phase == TouchPhase.Began )
        {
            swipeStartPos = touchWorldPos;
        }
        else if (touch.phase == TouchPhase.Ended)
        {
            Vector2 swipeDelta = touchWorldPos - swipeStartPos;

            if(swipeDelta.magnitude < minSwipeDistance)
            {
                return;
            }
            moveDirection = swipeDelta.normalized;
            isMoving = true;
        }
    }

    void IncreaseBalloonSpeed()
    {
        if (isMoving)
        {
            currentMoveSpeed += speedIncreaseRate * Time.deltaTime;
            currentMoveSpeed = Mathf.Clamp(currentMoveSpeed, startMoveSpeed, maxMoveSpeed);
        }
    }

    void MoveBalloon()
    {
        if(isMoving)
        {
            transform.position += (Vector3)(moveDirection * currentMoveSpeed * Time.deltaTime);
        }
    }

    void ApplyTilt()
    {
        float deltaX = transform.position.x - lastPos.x;

        float targetTilt = -deltaX * maxTilt * 20f;
        targetTilt = Mathf.Clamp(targetTilt, -maxTilt, maxTilt);

        float currentTilt = Mathf.LerpAngle(transform.eulerAngles.z, targetTilt, tiltSmooth * Time.deltaTime);

        transform.rotation = Quaternion.Euler(0, 0, currentTilt);

        lastPos = transform.position;
    }
}
