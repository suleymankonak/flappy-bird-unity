using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int score = 0;
    [SerializeField] private TMP_Text scoreText;

    private void Start()
    {
        score = 0;
        UpdateScoreText();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Increment score when passing through the gap
        if (collision.CompareTag("pointer"))
        {
            score++;
            UpdateScoreText();
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }
}
