using UnityEngine;

public class GameOverHandler : MonoBehaviour
{
    [SerializeField] private Canvas gameOverCanvas;

    private void Start()
    {
        if (gameOverCanvas != null)
        {
            gameOverCanvas.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if collided with an object that should trigger game over
        if (collision.CompareTag("obje"))
        {
            Time.timeScale = 0;
            if (gameOverCanvas != null)
            {
                gameOverCanvas.enabled = true;
            }
        }
    }
}
