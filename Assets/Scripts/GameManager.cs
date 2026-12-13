using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; set; }

    public int playerScore;
    public int enemyScore;
    private int _maxEnemyScore;
    public bool isGameActive;

    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private GameObject _pauseScreen;
    [SerializeField] private GameObject _gameOverScreen;

    private void Awake()
    {
        Instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1f;
        _maxEnemyScore = 3;
        _pauseScreen.SetActive(false);
        _gameOverScreen.SetActive(false);
        isGameActive = true;
        //UpdateScore();
    }

    // Update is called once per frame
    void Update()
    {
       if(isGameActive == true)
       {
            IsGameOver();
            UpdateScore();
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Pause();
            }
       }
    }
    public void UpdateScore()
    {
        _scoreText.text = "Score : " + playerScore + " - " + enemyScore;
    }
    public void Resume()
    {
        isGameActive = true;
        Time.timeScale = 1f;
        _pauseScreen.SetActive(false);
    }
    public void Pause()
    {
        
        isGameActive = false;
        Time.timeScale = 0f;
        _pauseScreen.SetActive(true);
    }
    public void TryAgain()
    {
        SceneManager.LoadScene(1);
    }
    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public bool IsGameOver()
    {
        if (enemyScore >= _maxEnemyScore)
        {
            _gameOverScreen.SetActive(true);
            return isGameActive = false;
        }
        else
        {
            return isGameActive = true;
        }
    }
}