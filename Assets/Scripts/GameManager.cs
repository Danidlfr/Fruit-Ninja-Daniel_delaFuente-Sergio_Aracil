using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public List<GameObject> targets;

    public float spawnRate = 1.0f;

    private int score;
    private string gameOverText;
    public string scoreText;
    private int maxScore;
    private const string MAX_SCORE = "MAX_SCORE";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        gameState = GameState.inGame;
        score = 0;
        scoreText ="Puntuación " + score;
        StartCoroutine(SpawnTarget());
        ShowMaxScore();    
    }

    IEnumerator SpawnTarget()
    {
        while (gameState == GameState.inGame)
        {
            yield return new WaitForSeconds(spawnRate);

            int index = Random.Range(0, targets.Count);
            Vector3 spawnPos = new Vector3(
                Random.Range(-4f, 4f),
                -6f,
                0f
            );

            Instantiate(targets[index], spawnPos, Quaternion.identity);
        }
    }

    public void UpdateScore(int scoreToAdd){
        score = score + scoreToAdd;
        scoreText = "Puntuación " + score;
    }

    public void GameOver(){
        gameOverText = "GAME OVER";
        gameState = GameState.gameOver;
        SetMaxScore();

        Invoke("RestartGame", 5);
    }
    public enum GameState{
        loading,
        inGame,
        gameOver
    }
    public GameState gameState;

    public void RestartGame(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ShowMaxScore(){
        maxScore = PlayerPrefs.GetInt(MAX_SCORE, 0);
        scoreText = "Max Score: " + maxScore; 
    }

    public void SetMaxScore(){
        if(score > maxScore){
            PlayerPrefs.SetInt(MAX_SCORE, score);
        }
    }
}
