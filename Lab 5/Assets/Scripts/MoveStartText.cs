using UnityEngine;

public class MoveStartText : MonoBehaviour
{
    public float speed = 2f; 
    public float distance = 3f;
    Vector2 startPosition;
    Vector2 targetPosition;
    bool movingTowardsTarget = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.localPosition; 
        targetPosition = startPosition + new Vector2(0, distance);
    }

    // Update is called once per frame
    void Update()
    {
        float step = speed * Time.deltaTime;
        transform.localPosition = Vector2.MoveTowards(transform.localPosition, movingTowardsTarget ? targetPosition : startPosition, step);

        if ((Vector2)transform.localPosition == targetPosition)
        {
            movingTowardsTarget = false; 
        }
        else if ((Vector2)transform.localPosition == startPosition)
        {
            movingTowardsTarget = true; 
        }
    }
}
