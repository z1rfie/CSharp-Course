using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class LineBall : MonoBehaviour
{
    public int maxReflections = 5; 
    public float maxDistance = 100f;
    public Color rayColor = Color.white;
    public float rayWidth = 0.5f;

    public float launchForce = 15f; 
    public Key launchKey = Key.Space;

    private LineRenderer lineRenderer;
    private Vector3 randomDirection;
    private Rigidbody rb;
    private bool canLaunch = true; 

    void Start()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.startWidth = rayWidth;
        lineRenderer.endWidth = rayWidth;
        lineRenderer.material = new Material(Shader.Find("Unlit/Color")) { color = rayColor };

        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; 

        GenerateRandomDirection();
    }

    void Update()
    {
        if (canLaunch)
        {
            UpdateBouncingRay();

            if (Keyboard.current[launchKey].wasPressedThisFrame)
            {
                LaunchBall();
            }
        }
    }

    void GenerateRandomDirection()
    {
        randomDirection = new Vector3(
            Random.Range(-1f, 1f),
            0,
            Random.Range(-1f, 1f)
        ).normalized;
    }

    void UpdateBouncingRay()
    {
        Ray ray = new Ray(transform.position, randomDirection);
        List<Vector3> points = new List<Vector3>();
        points.Add(transform.position);

        int reflectionsLeft = maxReflections;
        float distanceLeft = maxDistance;

        while (reflectionsLeft > 0 && distanceLeft > 0)
        {
            if (Physics.Raycast(ray, out RaycastHit hit, distanceLeft))
            {
                points.Add(hit.point);
                distanceLeft -= hit.distance;
                ray = new Ray(hit.point, Vector3.Reflect(ray.direction, hit.normal));
                reflectionsLeft--;
            }
            else
            {
                points.Add(ray.origin + ray.direction * distanceLeft);
                break;
            }
        }

        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPositions(points.ToArray());
    }

    void LaunchBall()
    {
        rb.isKinematic = false; 
        rb.AddForce(randomDirection * launchForce, ForceMode.Impulse); // запускаем шар
        lineRenderer.enabled = false; 
        canLaunch = false; 
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Goal"))
        {
            PauseGame();
        }
    }

    void PauseGame()
    {
        Time.timeScale = 0f; 
    }


    void OnMouseDown()
    {
        if (!canLaunch && rb.linearVelocity.magnitude < 0.1f)
        {
            ResetBall();
        }
    }

    void ResetBall()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        transform.position = Vector3.zero; 

        lineRenderer.enabled = true;
        canLaunch = true;
        GenerateRandomDirection();
    }
}