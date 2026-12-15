using System;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private GameContext _context;
    [SerializeField] private TextMeshProUGUI _text;

    public bool IsPlaying => _context.IsPlaying;

    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        if (_context == null) _context = new GameContext();
        _context.GameStart();
    }

    public void GetScore(int score)
    {
        _context.GetScore(score);
        _text.text = "Score: " + _context.CurrentScore;
    }

    public void GameOver()
    {
        
    }
    
}
