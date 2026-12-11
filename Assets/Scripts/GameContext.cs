public class GameContext
{
    private int _currentScore;
    private bool _gameStarted;
    
    public int CurrentScore => _currentScore;
    public bool GameStarted => _gameStarted;

    public void GameStart()
    {
        _gameStarted = true;
    }

    public void GameEnd()
    {
        _gameStarted = false;
    }
    
    public void GetScore(int value)
    {
        _currentScore += value;
    }

    public void InitializeField()
    {
        _currentScore = 0;
    }
}
