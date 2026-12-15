public class GameContext
{
    private int _currentScore;
    private bool _isPlaying;
    
    public int CurrentScore => _currentScore;
    public bool IsPlaying => _isPlaying;

    public void GameStart()
    {
        InitializeField();
        _isPlaying = true;
    }

    public void GameEnd()
    {
        _isPlaying = false;
    }
    
    public void GetScore(int value)
    {
        _currentScore += value;
    }

    private void InitializeField()
    {
        _currentScore = 0;
    }
}
