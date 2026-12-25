using UnityEngine;

public class CircleMovement : MonoBehaviour
{
    [Header("円の中心")]
    [SerializeField] private Transform circleCenter;

    [Header("半径")]
    [SerializeField] private float innerRadius = 2f;
    [SerializeField] private float outerRadius = 3.5f;

    [Header("移動速度")]
    [SerializeField] private float rotationSpeed = 120f;

    [Header("開始位置")]
    [SerializeField] private float startAngle = 90f;
    [SerializeField] private bool startOnOuterCircle;

    private float currentAngle;
    private bool isOuterCircle;

    public bool IsOuterCircle => isOuterCircle;

    private void Start()
    {
        currentAngle = startAngle;
        isOuterCircle = startOnOuterCircle;

        UpdatePosition();
    }

    private void Update()
    {
        MoveAroundCircle();
        SwitchCircle();
        UpdatePosition();
    }

    private void MoveAroundCircle()
    {
        float input = Input.GetAxisRaw("Horizontal");

        // 右入力で時計回り、左入力で反時計回り
        currentAngle -= input * rotationSpeed * Time.deltaTime;
    }

    private void SwitchCircle()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isOuterCircle = !isOuterCircle;
        }
    }

    private void UpdatePosition()
    {
        if (circleCenter == null)
        {
            return;
        }

        float radius = isOuterCircle ? outerRadius : innerRadius;
        float radians = currentAngle * Mathf.Deg2Rad;

        Vector3 position = circleCenter.position;

        position.x += Mathf.Cos(radians) * radius;
        position.y += Mathf.Sin(radians) * radius;

        transform.position = position;
    }
}