using UnityEngine;
using UnityEngine.InputSystem; 

public class ButtonClick : MonoBehaviour
{
    private Vector3 originalPosition;
    private bool isPressed = false;
    public float pressOffset = 0.05f;
    public GameObject[] objectsToRemove;
    public GameObject[] objectsToSpawn;
    public Vector3 spawnPosition = Vector3.zero;

    // Start is called once before the first execution of Update
    void Start()
    {
        originalPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame) 
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()), Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                isPressed = true;
                transform.position = originalPosition + Vector3.down * pressOffset;
            }
        }

        if (isPressed && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            transform.position = originalPosition;
            isPressed = false;
            
            if (!isPressed)
            {
                foreach (GameObject obj in objectsToRemove)
                {
                    if (obj != null) Destroy(obj);
                }

                foreach (GameObject objPrefab in objectsToSpawn)
                {
                    if (objPrefab != null)
                    {
                        objPrefab.SetActive(true);
                    }
                }
            }
        }
    }
}
