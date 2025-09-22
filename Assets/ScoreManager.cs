using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance; // Only one instance variable for access - singleton to be called in another script

    public TextMeshProUGUI scoreText; // Display score

    private int score = 0; // Variable to store score

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        UpdateScoreText();
    }

    public void AddScore(int amount)
    {
        score += amount; // Variable to add points to the score
        UpdateScoreText(); // Update score
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score.ToString(); // Update score display

    }
}
