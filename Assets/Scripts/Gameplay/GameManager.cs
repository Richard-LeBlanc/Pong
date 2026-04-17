using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Ball ball;
    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI computerScoreText;
    private int player1Score = 0;
    private int computerScore = 0;

    public void PlayerScored()
    {
        player1Score++;
        Debug.Log("Player Score: " + player1Score);
        playerScoreText.text = player1Score.ToString();
        ball.ResetPosition();
        ball.Launch();
    }

    public void ComputerScored()
    {
        computerScore++;
        Debug.Log("Computer Score: " + computerScore);
        computerScoreText.text = computerScore.ToString();
        ball.ResetPosition();
        ball.Launch();
    }


}
