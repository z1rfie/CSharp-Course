using UnityEngine;
using TMPro;

public class StartGame : MonoBehaviour
{
    private bool gameStarted = false;
    private bool gameOver = false;

    public GameObject[] objectsToRemove;
    public GameObject[] objectsToSpawn;
    public GameObject[] textGameOver;
    
    public FlappyBird bird;

    // Update is called once per frame
    void Update()
    {
        if (gameOver) return;

        if (!gameStarted && Input.GetMouseButtonDown(0))
        {
            GameBegin();
            gameStarted = true;
            return;
        }

        if (gameStarted && Input.GetMouseButtonDown(0))
        {
            bird.Jump();
        }
    }

    void GameBegin()
    {
        foreach (GameObject obj in objectsToRemove)
        {
            if (obj != null) Destroy(obj);
        }

        foreach (GameObject obj in objectsToSpawn)
        {
            if (obj != null) obj.SetActive(true);
        }
    }

    public void GameOver()
    {
        foreach (GameObject obj in textGameOver)
        {
            if (obj != null) obj.SetActive(true);
        }

        if (bird.TryGetComponent<SpriteRenderer>(out var renderer))
        {
            renderer.color = new Color(1f, 0.5f, 0.5f, 1f); 
        }

        gameOver = true;
        Time.timeScale = 0f;
    }
}
