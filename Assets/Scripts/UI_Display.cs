using System;
using TMPro;
using UnityEngine;

public class UI_Display : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private void Start()
    {
        GameManager.scoreAddDelegate += UpdateScore;
    }

    void UpdateScore(int score)
    {
        scoreText.text = score.ToString();
    }
}
