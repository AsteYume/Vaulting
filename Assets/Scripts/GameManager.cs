using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private GameContext _context;
    
    public event Action<int> OnGetScore;

    public bool IsPlaying => _context.IsPlaying;

    private void Awake()
    {
        Init();
    }
    
    public void GetScore(int value)
    {
        OnGetScore?.Invoke(value);
        _context.GetScore(value);
    }

    private void Init()
    {
        if (_context == null) _context = new GameContext();
        _context.InitializeField();
    }
    
}
