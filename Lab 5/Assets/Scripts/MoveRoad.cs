using UnityEngine;
using UnityEditor;

public class MoveRoad : MonoBehaviour
{
    public float speed = 2f;
    public GameObject road; 

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime); 

        if (transform.position.x < -6.3f)
        {
            Instantiate(road, new Vector2(7.127f, -4), Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
