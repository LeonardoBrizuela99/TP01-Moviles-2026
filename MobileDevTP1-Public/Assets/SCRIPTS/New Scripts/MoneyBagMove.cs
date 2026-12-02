using UnityEngine;

public class MoneyBagMove : MonoBehaviour
{
    private float speed;
    private float distance;
    private Vector3 direction;
    private Vector3 startPos;
    private float startTime;

    public void Setup(float newSpeed, float newDistance, Vector3 newDirection)
    {
        speed = newSpeed;
        distance = newDistance;
        direction = newDirection.normalized;
        startPos = transform.position;
        startTime = Time.time;
    }

    void Update()
    {
        if (distance <= 0f) return;

        float t = Mathf.PingPong((Time.time - startTime) * speed + distance / 2f, distance);
        transform.position = startPos + direction * (t - distance / 2f);
    }
}