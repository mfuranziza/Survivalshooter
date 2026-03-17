using UnityEngine;
using System;

public enum GameState { IDLE, SCANNING, PLAYING, GAME_OVER }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameState CurrentState { get; private set; } = GameState.IDLE;

    public event Action<GameState> OnGameStateChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void TransitionTo(GameState newState)
    {
        CurrentState = newState;
        Debug.Log($"GameState changed to: {newState}");
        OnGameStateChanged?.Invoke(newState);
    }

    public void TransitionToIDLE()     { TransitionTo(GameState.IDLE); }
    public void TransitionToSCANNING() { TransitionTo(GameState.SCANNING); }
    public void TransitionToPLAYING()  { TransitionTo(GameState.PLAYING); }
    public void TransitionToGAMEOVER() { TransitionTo(GameState.GAME_OVER); }
}