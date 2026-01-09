using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    public delegate void ScoreAddDelegate(int newScore);

    public static ScoreAddDelegate scoreAddDelegate;

    private int score;

    private bool isPlaying = true;

    private float offsetTime = 2f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void Update()
    {
        if (!isPlaying && offsetTime>0)
        {
            offsetTime -= Time.deltaTime;
            
        }

        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.DownArrow) ||
             Input.GetKeyDown(KeyCode.KeypadEnter)) && offsetTime <= 0)
        {
            SceneManager.LoadScene(0);
        }
    }

    public static void AddScore(int scoreAdd)
    {
        if (!instance)
        {
            return;
        }
        instance.score += scoreAdd;
        scoreAddDelegate?.Invoke(instance.score);
    }

    public static void EndGame()
    {
        if (!instance) return;

        instance.isPlaying = false;
    }

    public static bool IsPlaying()
    {
        if (!instance) return false;
        return instance.isPlaying;
    }
}
