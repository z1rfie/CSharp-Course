using UnityEngine;

public class Pipes : MonoBehaviour
{
    public float speed = 2f;
    private float leftEdge;

    private void Start()
    {
        leftEdge = Camera.main.ScreenToWorldPoint(Vector3.zero).x - 1f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < leftEdge )
        {
            Destroy(gameObject);
        }
    }
}
