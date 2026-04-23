using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject endGamePanel;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI remainingText;

    void FixedUpdate()
    {
        // Atualiza tempo
        GameController.timeElapsed += Time.deltaTime;

        // Atualiza textos
        scoreText.text = "Score: " + GameController.score;
        timeText.text = "Tempo: " + Mathf.FloorToInt(GameController.timeElapsed);

        // Game Over
        if (GameController.gameOver)
        {
            endGamePanel.SetActive(true);
        }

        if (remainingText != null)
        {
            remainingText.text = "Restantes: " + GameController.Remaining();
        }

        if (endGamePanel != null && GameController.gameOver)
        {
            endGamePanel.SetActive(true);
        }
    }
}