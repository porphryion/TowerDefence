using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState { Playing, Shopping, GameOver }

    public static GameManager Instance { get; private set; }

    public static event Action<GameState> OnGameStateChanged;
    public static event Action<int> OnWaveStarted;

    public GameState CurrentState { get; private set; } = GameState.Playing;
    public int CurrentWave { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartWave(int waveNumber)
    {
        CurrentWave = waveNumber;
        OnWaveStarted?.Invoke(waveNumber);
    }

    public void EnterShop()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.Shopping;
        OnGameStateChanged?.Invoke(CurrentState);
    }

    public void CloseShop()
    {
        if (CurrentState != GameState.Shopping) return;

        CurrentState = GameState.Playing;
        OnGameStateChanged?.Invoke(CurrentState);
    }

    public void EndGame()
    {
        if (CurrentState == GameState.GameOver) return;

        CurrentState = GameState.GameOver;
        OnGameStateChanged?.Invoke(CurrentState);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            OnGameStateChanged = null;
            OnWaveStarted = null;
        }
    }
}
